using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Core.Collectors.EntraId;

public class NamedLocationCollector : IEntityCollector<CollectedNamedLocation>
{
    private readonly GraphServiceClient _graphClient;
    private readonly ILogger<NamedLocationCollector> _logger;

    public string EntityType => "NamedLocations";

    public NamedLocationCollector(GraphServiceClient graphClient, ILogger<NamedLocationCollector> logger)
    {
        _graphClient = graphClient;
        _logger = logger;
    }

    public async IAsyncEnumerable<IReadOnlyList<CollectedNamedLocation>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting named location collection for run {RunId}", context.RunId);
        var batch = new List<CollectedNamedLocation>(batchSize);

        var response = await _graphClient.Identity.ConditionalAccess.NamedLocations
            .GetAsync(config => { config.QueryParameters.Top = 999; }, cancellationToken);

        if (response?.Value is null) yield break;

        string? nextLink = response.OdataNextLink;
        foreach (var loc in response.Value)
        {
            if (Map(loc, context) is { } collected) batch.Add(collected);
            if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
        }

        while (!string.IsNullOrEmpty(nextLink))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = await _graphClient.Identity.ConditionalAccess.NamedLocations
                .WithUrl(nextLink).GetAsync(cancellationToken: cancellationToken);
            if (next?.Value is null) break;
            foreach (var loc in next.Value)
            {
                if (Map(loc, context) is { } collected) batch.Add(collected);
                if (batch.Count >= batchSize) { yield return batch.ToList(); batch.Clear(); }
            }
            nextLink = next.OdataNextLink;
        }

        if (batch.Count > 0) yield return batch.ToList();
    }

    private CollectedNamedLocation? Map(NamedLocation loc, CollectionContext context)
    {
        try
        {
            var locType = loc switch
            {
                IpNamedLocation => "ip",
                CountryNamedLocation => "country",
                _ => "unknown"
            };

            bool? isTrusted = loc switch
            {
                IpNamedLocation ip => ip.IsTrusted,
                _ => null // CountryNamedLocation has no IsTrusted concept
            };

            JsonElement? countriesAndRegions = loc is CountryNamedLocation cnl
                ? RawJsonSanitizer.Serialize(cnl.CountriesAndRegions)
                : null;

            JsonElement? ipRanges = loc is IpNamedLocation ipl
                ? RawJsonSanitizer.Serialize(ipl.IpRanges)
                : null;

            return new CollectedNamedLocation
            {
                Id = loc.Id ?? throw new InvalidOperationException("Id is null"),
                RunId = context.RunId,
                TenantId = context.TenantId,
                CollectionTimestamp = context.CollectionTimestamp,
                DisplayName = loc.DisplayName,
                LocationType = locType,
                IsTrusted = isTrusted,
                CountriesAndRegions = countriesAndRegions,
                IpRanges = ipRanges,
                RawJson = RawJsonSanitizer.Serialize(loc)
            };
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Failed to map named location {Id}", loc.Id); return null; }
    }
}
