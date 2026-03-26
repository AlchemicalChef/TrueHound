using System.Diagnostics;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TrueHound.Core.Collectors;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.Common;
using TrueHound.Core.Models.EntraId;

namespace TrueHound.Functions.Activities.EntraId;

public class CollectUsersActivity
{
    private readonly IEntityCollector<CollectedUser> _collector;
    private readonly IKustoIngestionService _kustoIngestion;
    private readonly ILogger<CollectUsersActivity> _logger;

    public CollectUsersActivity(
        IEntityCollector<CollectedUser> collector,
        IKustoIngestionService kustoIngestion,
        ILogger<CollectUsersActivity> logger)
    {
        _collector = collector;
        _kustoIngestion = kustoIngestion;
        _logger = logger;
    }

    [Function(nameof(CollectUsersActivity))]
    public async Task<CollectionResult> Run(
        [ActivityTrigger] CollectionContext context,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var count = 0;
        var errors = new List<string>();

        _logger.LogInformation(
            "Starting user collection activity for run {RunId}", context.RunId);

        try
        {
            await foreach (var batch in _collector.CollectBatchedAsync(context, cancellationToken: cancellationToken))
            {
                try
                {
                    await _kustoIngestion.IngestBatchAsync("Users", batch, context, cancellationToken);
                    count += batch.Count;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Failed to ingest user batch of {Count} for run {RunId}",
                        batch.Count, context.RunId);
                    errors.Add($"Ingestion failed for batch: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "User collection failed for run {RunId}", context.RunId);
            errors.Add($"Collection failed: {ex.Message}");
        }

        stopwatch.Stop();

        _logger.LogInformation(
            "User collection completed for run {RunId}: {Count} records, {Errors} errors, {Duration}",
            context.RunId, count, errors.Count, stopwatch.Elapsed);

        return new CollectionResult
        {
            EntityType = "Users",
            RecordCount = count,
            Duration = stopwatch.Elapsed,
            Errors = errors
        };
    }
}
