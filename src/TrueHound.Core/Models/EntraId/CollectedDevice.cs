using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedDevice : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? DeviceId { get; set; }
    public string? OperatingSystem { get; set; }
    public string? OperatingSystemVersion { get; set; }
    public string? TrustType { get; set; }
    public bool? AccountEnabled { get; set; }
    public bool? IsCompliant { get; set; }
    public bool? IsManaged { get; set; }
    public DateTime? ApproximateLastSignInDateTime { get; set; }
    public bool? OnPremisesSyncEnabled { get; set; }
    public string? OnPremisesSecurityIdentifier { get; set; }
}
