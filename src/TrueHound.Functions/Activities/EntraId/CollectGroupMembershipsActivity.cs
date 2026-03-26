using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectGroupMembershipsActivity
{
    private readonly IEntityCollector<CollectedGroupMembership> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectGroupMembershipsActivity> _logger;

    public CollectGroupMembershipsActivity(IEntityCollector<CollectedGroupMembership> collector, IKustoIngestionService kustoIngestion, ILogger<CollectGroupMembershipsActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectGroupMembershipsActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();
        try
        {
            await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try { await _kustoIngestion.IngestBatchAsync("GroupMemberships", batch, context, cancellationToken); count += batch.Count; }
                catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); }
            }
        }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "GroupMemberships", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}
