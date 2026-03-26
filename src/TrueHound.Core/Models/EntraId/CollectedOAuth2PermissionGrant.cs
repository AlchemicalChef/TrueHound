using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedOAuth2PermissionGrant : CollectedEntityBase
{
    public string? ClientId { get; set; }
    public string? ConsentType { get; set; }
    public string? PrincipalId { get; set; }
    public string? ResourceId { get; set; }
    public string? Scope { get; set; }
}
