using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

/// <summary>
/// Collects /servicePrincipals/{id}/appRoleAssignments — the permissions each SP HOLDS
/// on other resources (e.g., "this managed identity has Mail.Read on Microsoft Graph").
/// </summary>
public class SpAppRoleAssignmentCollector : IEntityCollector<CollectedSpAppRoleAssignment>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<SpAppRoleAssignmentCollector> _logger;

    public string EntityType => "SpAppRoleAssignments";

    public SpAppRoleAssignmentCollector(GraphServiceClient graphClient, ILogger<SpAppRoleAssignmentCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedSpAppRoleAssignment>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting SP app role assignment (outgoing) collection for run {RunId}", context.RunId);
        var batch = new List<CollectedSpAppRoleAssignment>(batchSize);

        // Get all SPs
        var spIds = new List<(string Id, string? DisplayName)>();
        var response = await _graphClient.ServicePrincipals.GetAsync(c =>
        {
            c.QueryParameters.Top = 999;
            c.QueryParameters.Select = new[] { "id", "displayName" };
        }, cancellationToken);

        if (response?.Value is not null)
            spIds.AddRange(response.Value.Where(s => s.Id is not null).Select(s => (s.Id!, s.DisplayName)));

        var nextLink = response?.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.ServicePrincipals.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            spIds.AddRange(next.Value.Where(s => s.Id is not null).Select(s => (s.Id!, s.DisplayName)));
            nextLink = next.OdataNextLink;
        }

        foreach (var (spId, spDisplayName) in spIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var assignments = await GetOutgoingAssignmentsAsync(spId, spDisplayName, context, cancellationToken);
            batch.AddRange(assignments);
            while (batch.Count >= batchSize) { yield return batch.GetRange(0, batchSize); batch.RemoveRange(0, batchSize); }
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private async Task<List<CollectedSpAppRoleAssignment>> GetOutgoingAssignmentsAsync(
        string spId, string? spDisplayName, CollectionContext ctx, CancellationToken ct)
    {
        var result = new List<CollectedSpAppRoleAssignment>();
        try
        {
            var response = await _graphClient.ServicePrincipals[spId].AppRoleAssignments
                .GetAsync(c => { c.QueryParameters.Top = 999; }, ct);
            if (response?.Value is null) return result;

            foreach (var a in response.Value)
            {
                if (a.Id is null) continue;
                result.Add(new CollectedSpAppRoleAssignment
                {
                    Id = a.Id,
                    RunId = ctx.RunId,
                    TenantId = ctx.TenantId,
                    CollectionTimestamp = ctx.CollectionTimestamp,
                    ServicePrincipalId = spId,
                    ServicePrincipalDisplayName = spDisplayName,
                    AppRoleId = a.AppRoleId?.ToString(),
                    ResourceId = a.ResourceId?.ToString(),
                    ResourceDisplayName = a.ResourceDisplayName,
                    CreatedDateTime = a.CreatedDateTime?.UtcDateTime,
                    RawJson = RawJsonSanitizer.Serialize(a)
                });
            }

            var nextLink = response.OdataNextLink;
            while (!string.IsNullOrEmpty(nextLink))
            {
                ct.ThrowIfCancellationRequested();
                var next = await _graphClient.ServicePrincipals[spId].AppRoleAssignments
                    .WithUrl(nextLink).GetAsync(cancellationToken: ct);
                if (next?.Value is null) break;
                foreach (var a in next.Value)
                {
                    if (a.Id is null) continue;
                    result.Add(new CollectedSpAppRoleAssignment
                    {
                        Id = a.Id,
                        RunId = ctx.RunId,
                        TenantId = ctx.TenantId,
                        CollectionTimestamp = ctx.CollectionTimestamp,
                        ServicePrincipalId = spId,
                        ServicePrincipalDisplayName = spDisplayName,
                        AppRoleId = a.AppRoleId?.ToString(),
                        ResourceId = a.ResourceId?.ToString(),
                        ResourceDisplayName = a.ResourceDisplayName,
                        CreatedDateTime = a.CreatedDateTime?.UtcDateTime,
                        RawJson = RawJsonSanitizer.Serialize(a)
                    });
                }
                nextLink = next.OdataNextLink;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get outgoing app role assignments for SP {SpId}", spId);
        }
        return result;
    }
}
