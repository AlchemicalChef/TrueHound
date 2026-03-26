using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class AdministrativeUnitCollector : IEntityCollector<CollectedAdministrativeUnit>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<AdministrativeUnitCollector> _logger;

    public string EntityType => "AdministrativeUnits";

    public AdministrativeUnitCollector(GraphServiceClient graphClient, ILogger<AdministrativeUnitCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedAdministrativeUnit>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting administrative unit collection for run {RunId}", context.RunId);
        var batch = new List<CollectedAdministrativeUnit>(batchSize);

        var response = await _graphClient.Directory.AdministrativeUnits.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select = new[]
            {
                "id", "displayName", "description", "isMemberManagementRestricted"
            };
        }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var au in response.Value)
        {
            if (MapAdministrativeUnit(au, context) is { } collected)
                batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Directory.AdministrativeUnits
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var au in next.Value)
            {
                if (MapAdministrativeUnit(au, context) is { } collected)
                    batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedAdministrativeUnit? MapAdministrativeUnit(AdministrativeUnit au, CollectionContext context)
    {
        try
        {
            return new CollectedAdministrativeUnit
            {
                Id = au.Id!,
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = au.DisplayName,
                Description = au.Description,
                IsMemberManagementRestricted = au.IsMemberManagementRestricted,
                RawJson = RawJsonSanitizer.Serialize(au)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map AU {Id}", au.Id); return null; }
    }
}
