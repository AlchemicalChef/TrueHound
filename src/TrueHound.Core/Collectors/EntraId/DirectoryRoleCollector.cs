using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DirectoryRoleCollector : IEntityCollector<CollectedDirectoryRole>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DirectoryRoleCollector> _logger;

    public string EntityType => "DirectoryRoles";

    public DirectoryRoleCollector(GraphServiceClient graphClient, ILogger<DirectoryRoleCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDirectoryRole>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting directory role collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDirectoryRole>(batchSize);

        // directoryRoles returns only activated roles — no pagination needed typically
        var response = await _graphClient.DirectoryRoles.GetAsync(config =>
        {
            config.QueryParameters.Select = new[]
            {
                "id", "displayName", "description", "roleTemplateId"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        foreach (var role in response.Value)
        {
            try
            {
                batch.Add(new CollectedDirectoryRole
                {
                    Id = role.Id!,
                    RunId = context.RunId,
                    TenantId = context.TenantId,
                    CollectionTimestamp = context.CollectionTimestamp,
                    DisplayName = role.DisplayName,
                    Description = role.Description,
                    RoleTemplateId = role.RoleTemplateId,
                    RawJson = RawJsonSanitizer.Serialize(role)
                });
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Failed to map directory role {Id}", role.Id); }
        }

        if (batch.Count > 0) yield return batch.ToList();
    }
}
