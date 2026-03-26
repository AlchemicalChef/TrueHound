using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class AppRoleAssignmentCollector : IEntityCollector<CollectedAppRoleAssignment>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<AppRoleAssignmentCollector> _logger;

    public string EntityType => "AppRoleAssignments";

    public AppRoleAssignmentCollector(GraphServiceClient graphClient, ILogger<AppRoleAssignmentCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedAppRoleAssignment>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting app role assignment collection for run {RunId}", context.RunId);
        var batch = new List<CollectedAppRoleAssignment>(batchSize);

        var servicePrincipals = await GetAllServicePrincipalsAsync(cancellationToken);

        foreach (var (spId, spDisplayName) in servicePrincipals)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var assignments = await GetAssignmentsForSpAsync(spId, spDisplayName, context, cancellationToken);
            batch.AddRange(assignments);

            while (batch.Count >= batchSize)
            {
                yield return batch.GetRange(0, batchSize);
                batch.RemoveRange(0, batchSize);
            }
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private async Task<List<(string Id, string? DisplayName)>> GetAllServicePrincipalsAsync(CancellationToken cancellationToken)
    {
        var result = new List<(string Id, string? DisplayName)>();

        var response = await _graphClient.ServicePrincipals.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[] { "id", "displayName" };
        }, cancellationToken);

        if (response?.Value is null) return result;

        result.AddRange(response.Value.Where(sp => sp.Id is not null).Select(sp => (sp.Id!, sp.DisplayName)));

        var nextLink = response.OdataNextLink;
        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.ServicePrincipals.WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            result.AddRange(next.Value.Where(sp => sp.Id is not null).Select(sp => (sp.Id!, sp.DisplayName)));
            nextLink = next.OdataNextLink;
        }

        return result;
    }

    private async Task<List<CollectedAppRoleAssignment>> GetAssignmentsForSpAsync(
        string spId, string? spDisplayName, CollectionContext context, CancellationToken cancellationToken)
    {
        var assignments = new List<CollectedAppRoleAssignment>();
        try
        {
            var response = await _graphClient.ServicePrincipals[spId].AppRoleAssignedTo
                .GetAsync(config => { config.QueryParameters.Top = 999; }, cancellationToken);

            if (response?.Value is null) return assignments;

            foreach (var a in response.Value)
            {
                if (MapAssignment(a, spId, spDisplayName, context) is { } collected)
                    assignments.Add(collected);
            }

            var nextLink = response.OdataNextLink;
            while (!string.IsNullOrEmpty(nextLink))
            {
                var next = await _graphClient.ServicePrincipals[spId].AppRoleAssignedTo
                    .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
                if (next?.Value is null) break;
                foreach (var a in next.Value)
                {
                    if (MapAssignment(a, spId, spDisplayName, context) is { } collected)
                        assignments.Add(collected);
                }
                nextLink = next.OdataNextLink;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get app role assignments for SP {SpId}", spId);
        }

        return assignments;
    }

    private static CollectedAppRoleAssignment? MapAssignment(
        AppRoleAssignment assignment, string resourceId, string? resourceDisplayName, CollectionContext context)
    {
        if (assignment.Id is null) return null;
        return new CollectedAppRoleAssignment
        {
            Id = assignment.Id,
            RunId = context.RunId,
            TenantId = context.TenantId,
            CollectionTimestamp = context.CollectionTimestamp,
            AppRoleId = assignment.AppRoleId?.ToString(),
            PrincipalId = assignment.PrincipalId?.ToString(),
            PrincipalType = assignment.PrincipalType,
            PrincipalDisplayName = assignment.PrincipalDisplayName,
            ResourceId = resourceId,
            ResourceDisplayName = resourceDisplayName,
            CreatedDateTime = assignment.CreatedDateTime?.UtcDateTime,
            RawJson = RawJsonSanitizer.Serialize(assignment)
        };
    }
}
