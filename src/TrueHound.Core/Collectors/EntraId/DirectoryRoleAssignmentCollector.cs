using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DirectoryRoleAssignmentCollector : IEntityCollector<CollectedDirectoryRoleAssignment>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DirectoryRoleAssignmentCollector> _logger;

    public string EntityType => "DirectoryRoleAssignments";

    public DirectoryRoleAssignmentCollector(GraphServiceClient graphClient, ILogger<DirectoryRoleAssignmentCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDirectoryRoleAssignment>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting directory role assignment collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDirectoryRoleAssignment>(batchSize);

        var response = await _graphClient.RoleManagement.Directory.RoleAssignments.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "roleDefinitionId", "principalId", "directoryScopeId"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var assignment in response.Value)
        {
            if (MapAssignment(assignment, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.RoleManagement.Directory.RoleAssignments
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var assignment in next.Value)
            {
                if (MapAssignment(assignment, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedDirectoryRoleAssignment? MapAssignment(UnifiedRoleAssignment assignment, CollectionContext context)
    {
        try
        {
            return new CollectedDirectoryRoleAssignment
            {
                Id = assignment.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                RoleDefinitionId = assignment.RoleDefinitionId,
                PrincipalId = assignment.PrincipalId,
                DirectoryScopeId = assignment.DirectoryScopeId,
                RawJson = RawJsonSanitizer.Serialize(assignment)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map role assignment {Id}", assignment.Id); return null; }
    }
}
