using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class PimEligibleRoleAssignmentCollector : IEntityCollector<CollectedPimEligibleRoleAssignment>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<PimEligibleRoleAssignmentCollector> _logger;

    public string EntityType => "PimEligibleRoleAssignments";

    public PimEligibleRoleAssignmentCollector(GraphServiceClient graphClient, ILogger<PimEligibleRoleAssignmentCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedPimEligibleRoleAssignment>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting PIM eligible role assignment collection for run {RunId}", context.RunId);
        var batch = new List<CollectedPimEligibleRoleAssignment>(batchSize);

        var response = await _graphClient.RoleManagement.Directory.RoleEligibilityScheduleInstances
            .GetAsync(config =>
            {
                config.QueryParameters.Top = 999;
                config.QueryParameters.Select = new[]
                {
                    "id", "roleDefinitionId", "principalId", "directoryScopeId",
                    "memberType", "startDateTime", "endDateTime"
                };
            }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var item in response.Value)
        {
            if (Map(item, context) is { } collected) batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.RoleManagement.Directory.RoleEligibilityScheduleInstances
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var item in next.Value)
            {
                if (Map(item, context) is { } collected) batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedPimEligibleRoleAssignment? Map(UnifiedRoleEligibilityScheduleInstance item, CollectionContext context)
    {
        try
        {
            return new CollectedPimEligibleRoleAssignment
            {
                Id = item.Id ?? throw new InvalidOperationException("Id is null"),
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                RoleDefinitionId = item.RoleDefinitionId,
                PrincipalId = item.PrincipalId,
                DirectoryScopeId = item.DirectoryScopeId,
                MemberType = item.MemberType,
                StartDateTime = item.StartDateTime?.UtcDateTime,
                EndDateTime = item.EndDateTime?.UtcDateTime,
                RawJson = RawJsonSanitizer.Serialize(item)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map PIM eligible assignment {Id}", item.Id); return null; }
    }
}
