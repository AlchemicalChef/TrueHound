using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectServicePrincipalsActivity
{
    private readonly IEntityCollector<CollectedServicePrincipal> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectServicePrincipalsActivity> _logger;

    public CollectServicePrincipalsActivity(IEntityCollector<CollectedServicePrincipal> collector, IKustoIngestionService kustoIngestion, ILogger<CollectServicePrincipalsActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectServicePrincipalsActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();
        try
        {
            await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try { await _kustoIngestion.IngestBatchAsync("ServicePrincipals", batch, context, cancellationToken); count += batch.Count; }
                catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); }
            }
        }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "ServicePrincipals", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}
