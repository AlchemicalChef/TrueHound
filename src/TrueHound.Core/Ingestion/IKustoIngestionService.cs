using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Ingestion;

public interface IKustoIngestionService
{
    Task IngestBatchAsync<T>(
        string tableName,
        IReadOnlyList<T> records,
        CollectionContext context,
        CancellationToken cancellationToken = default) where T : ICollectedEntity;
}
