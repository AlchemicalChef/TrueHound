using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedGroupOwner : CollectedEntityBase
{
    public required string GroupId { get; set; }
    public required string OwnerId { get; set; }
    public string? OwnerType { get; set; }
}

public class CollectedApplicationOwner : CollectedEntityBase
{
    public required string ApplicationId { get; set; }
    public required string OwnerId { get; set; }
    public string? OwnerType { get; set; }
}

public class CollectedServicePrincipalOwner : CollectedEntityBase
{
    public required string ServicePrincipalId { get; set; }
    public required string OwnerId { get; set; }
    public string? OwnerType { get; set; }
}
