namespace TrueHound.Core.Models.Common;

public class SubscriptionCollectionContext
{
    public required CollectionContext Base { get; set; }
    public required string SubscriptionId { get; set; }
}
