namespace TrueHound.Core.Models.Common;

public interface ICollectedEntity
{
    string Id { get; }
    DateTime CollectionTimestamp { get; set; }
    string RunId { get; set; }
    string TenantId { get; set; }
}
