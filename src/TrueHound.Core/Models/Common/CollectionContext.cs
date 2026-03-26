namespace TrueHound.Core.Models.Common;

public class CollectionContext
{
    public required string RunId { get; set; }
    public required string TenantId { get; set; }
    public DateTime CollectionTimestamp { get; set; }
}
