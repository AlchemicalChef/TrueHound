using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectAdministrativeUnitsActivity
{
    private readonly IEntityCollector<CollectedAdministrativeUnit> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectAdministrativeUnitsActivity> _logger;

    public CollectAdministrativeUnitsActivity(IEntityCollector<CollectedAdministrativeUnit> collector, IKustoIngestionService kustoIngestion, ILogger<CollectAdministrativeUnitsActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectAdministrativeUnitsActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();
        try
        {
            await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try { await _kustoIngestion.IngestBatchAsync("AdministrativeUnits", batch, context, cancellationToken); count += batch.Count; }
                catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); }
            }
        }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "AdministrativeUnits", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}
