using Kusto.Data;
using Kusto.Data.Common;
using Kusto.Data.Net.Client;
using Microsoft.Extensions.Logging;

namespace TrueHound.Infrastructure;

public class KustoSchemaManager : IDisposable
{
    private readonly ICslAdminProvider _adminClient;
    private readonly string _database;
    private readonly ILogger<KustoSchemaManager> _logger;
    private bool _disposed;

    public KustoSchemaManager(string clusterUri, string database, ILogger<KustoSchemaManager> logger)
    {
        _database = database;
        _logger = logger;

        var kcsb = new KustoConnectionStringBuilder(clusterUri)
            .WithAadSystemManagedIdentity();

        _adminClient = KustoClientFactory.CreateCslAdminProvider(kcsb);
    }

    public async Task EnsureTablesExistAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Ensuring Kusto tables exist in database {Database}", _database);

        foreach (var (name, command) in KustoTableDefinitions.Tables)
        {
            try
            {
                await _adminClient.ExecuteControlCommandAsync(_database, command);
                _logger.LogInformation("Table {TableName} ensured", name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create/merge table {TableName}", name);
                throw;
            }
        }

        foreach (var (name, command) in KustoTableDefinitions.Mappings)
        {
            try
            {
                await _adminClient.ExecuteControlCommandAsync(_database, command);
                _logger.LogInformation("Mapping {MappingName} ensured", name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create mapping {MappingName}", name);
                throw;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _adminClient.Dispose();
    }
}
