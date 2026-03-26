using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Collectors;

public interface IEntityCollector<T> where T : ICollectedEntity
{
    string EntityType { get; }

    IAsyncEnumerable<IReadOnlyList<T>> CollectBatchedAsync(
        CollectionContext context,
        int batchSize = 1000,
        CancellationToken cancellationToken = default);
}
