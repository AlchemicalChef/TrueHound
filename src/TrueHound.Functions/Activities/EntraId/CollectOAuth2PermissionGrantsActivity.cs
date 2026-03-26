using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectOAuth2PermissionGrantsActivity
{
    private readonly IEntityCollector<CollectedOAuth2PermissionGrant> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectOAuth2PermissionGrantsActivity> _logger;

    public CollectOAuth2PermissionGrantsActivity(IEntityCollector<CollectedOAuth2PermissionGrant> collector, IKustoIngestionService kustoIngestion, ILogger<CollectOAuth2PermissionGrantsActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectOAuth2PermissionGrantsActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();
        try
        {
            await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try { await _kustoIngestion.IngestBatchAsync("OAuth2PermissionGrants", batch, context, cancellationToken); count += batch.Count; }
                catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); }
            }
        }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "OAuth2PermissionGrants", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}
