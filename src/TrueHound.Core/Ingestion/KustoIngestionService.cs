using System.Text;
using System.Text.Json;
using Kusto.Data;
using Kusto.Data.Common;
using Kusto.Ingest;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Ingestion;

public class KustoIngestionService : IKustoIngestionService, IDisposable
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        PropertyNamingPolicy = null // PascalCase to match Kusto column names
    };

    private readonly Lazy<IKustoIngestClient> _lazyIngestClient;
    private readonly KustoIngestionOptions _options;
    private readonly ILogger<KustoIngestionService> _logger;
    private bool _disposed;

    public KustoIngestionService(
        IOptions<KustoIngestionOptions> options,
        ILogger<KustoIngestionService> logger)
    {
        _options = options.Value;
        _logger = logger;

        _lazyIngestClient = new Lazy<IKustoIngestClient>(() =>
        {
            if (string.IsNullOrWhiteSpace(_options.IngestionUri))
                throw new InvalidOperationException(
                    "TrueHound:Kusto:IngestionUri is not configured. Set it in app settings or local.settings.json.");

            var kcsb = new KustoConnectionStringBuilder(_options.IngestionUri)
                .WithAadSystemManagedIdentity();

            return KustoIngestFactory.CreateManagedStreamingIngestClient(kcsb);
        });
    }

    // Constructor for testing with injected client
    internal KustoIngestionService(
        IKustoIngestClient ingestClient,
        KustoIngestionOptions options,
        ILogger<KustoIngestionService> logger)
    {
        _lazyIngestClient = new Lazy<IKustoIngestClient>(ingestClient);
        _options = options;
        _logger = logger;
    }

    public async Task IngestBatchAsync<T>(
        string tableName,
        IReadOnlyList<T> records,
        CollectionContext context,
        CancellationToken cancellationToken = default) where T : ICollectedEntity
    {
        if (records.Count == 0)
            return;

        _logger.LogDebug(
            "Ingesting {Count} records into {Table} for run {RunId}",
            records.Count, tableName, context.RunId);

        var json = JsonSerializer.Serialize(records, s_jsonOptions);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var properties = new KustoIngestionProperties(_options.Database, tableName)
        {
            Format = DataSourceFormat.multijson,
            IngestionMapping = new IngestionMapping
            {
                IngestionMappingReference = $"{tableName}_Mapping"
            }
        };

        try
        {
            await _lazyIngestClient.Value.IngestFromStreamAsync(stream, properties);

            _logger.LogInformation(
                "Successfully ingested {Count} records into {Table}",
                records.Count, tableName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to ingest {Count} records into {Table} for run {RunId}",
                records.Count, tableName, context.RunId);
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_lazyIngestClient.IsValueCreated && _lazyIngestClient.Value is IDisposable disposable)
            disposable.Dispose();
    }
}
