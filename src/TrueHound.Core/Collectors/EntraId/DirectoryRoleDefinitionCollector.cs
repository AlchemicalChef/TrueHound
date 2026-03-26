using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class DirectoryRoleDefinitionCollector : IEntityCollector<CollectedDirectoryRoleDefinition>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<DirectoryRoleDefinitionCollector> _logger;
    public string EntityType => "DirectoryRoleDefinitions";

    public DirectoryRoleDefinitionCollector(GraphServiceClient graphClient, ILogger<DirectoryRoleDefinitionCollector> logger)
    { _graphClient = graphClient; _logger = logger; }

    public async IAsyncEnumerable<IReadOnlyList<CollectedDirectoryRoleDefinition>> CollectBatchedAsync(
        CollectionContext context, int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting directory role definition collection for run {RunId}", context.RunId);
        var batch = new List<CollectedDirectoryRoleDefinition>(batchSize);

        var response = await _graphClient.RoleManagement.Directory.RoleDefinitions
            .GetAsync(config => { config.QueryParameters.Top = 999; }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var def in response.Value)
        {
            if (Map(def, context) is { } collected) batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.RoleManagement.Directory.RoleDefinitions
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var def in next.Value)
            {
                if (Map(def, context) is { } collected) batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedDirectoryRoleDefinition? Map(UnifiedRoleDefinition def, CollectionContext context)
    {
        try
        {
            return new CollectedDirectoryRoleDefinition
            {
                Id = def.Id ?? throw new InvalidOperationException("Id is null"),
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = def.DisplayName,
                Description = def.Description,
                IsBuiltIn = def.IsBuiltIn,
                IsEnabled = def.IsEnabled,
                TemplateId = def.TemplateId,
                RolePermissions = RawJsonSanitizer.Serialize(def.RolePermissions),
                RawJson = RawJsonSanitizer.Serialize(def)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map role definition {Id}", def.Id); return null; }
    }
}
