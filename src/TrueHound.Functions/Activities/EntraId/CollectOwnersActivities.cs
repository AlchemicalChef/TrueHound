using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectGroupOwnersActivity
{
    private readonly IEntityCollector<CollectedGroupOwner> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectGroupOwnersActivity> _logger;

    public CollectGroupOwnersActivity(IEntityCollector<CollectedGroupOwner> collector, IKustoIngestionService kustoIngestion, ILogger<CollectGroupOwnersActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectGroupOwnersActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew(); var count = 0; var errors = new List<string>();
        try { await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
        { try { await _kustoIngestion.IngestBatchAsync("GroupOwners", batch, context, cancellationToken); count += batch.Count; }
          catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); } } }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "GroupOwners", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}

public class CollectApplicationOwnersActivity
{
    private readonly IEntityCollector<CollectedApplicationOwner> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectApplicationOwnersActivity> _logger;

    public CollectApplicationOwnersActivity(IEntityCollector<CollectedApplicationOwner> collector, IKustoIngestionService kustoIngestion, ILogger<CollectApplicationOwnersActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectApplicationOwnersActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew(); var count = 0; var errors = new List<string>();
        try { await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
        { try { await _kustoIngestion.IngestBatchAsync("ApplicationOwners", batch, context, cancellationToken); count += batch.Count; }
          catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); } } }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "ApplicationOwners", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}

public class CollectServicePrincipalOwnersActivity
{
    private readonly IEntityCollector<CollectedServicePrincipalOwner> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectServicePrincipalOwnersActivity> _logger;

    public CollectServicePrincipalOwnersActivity(IEntityCollector<CollectedServicePrincipalOwner> collector, IKustoIngestionService kustoIngestion, ILogger<CollectServicePrincipalOwnersActivity> logger)
    { _collector = collector; _kustoIngestion = kustoIngestion; _logger = logger; }

    [Function(nameof(CollectServicePrincipalOwnersActivity))]
    public async Task<CollectionResult> Run([ActivityTrigger] CollectionContext context, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew(); var count = 0; var errors = new List<string>();
        try { await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
        { try { await _kustoIngestion.IngestBatchAsync("ServicePrincipalOwners", batch, context, cancellationToken); count += batch.Count; }
          catch (Exception ex) { _logger.LogError(ex, "Ingestion failed"); errors.Add($"Ingestion: {ex.Message}"); } } }
        catch (Exception ex) { _logger.LogError(ex, "Collection failed"); errors.Add($"Collection: {ex.Message}"); }
        return new CollectionResult { EntityType = "ServicePrincipalOwners", RecordCount = count, Duration = sw.Elapsed, Errors = errors };
    }
}
