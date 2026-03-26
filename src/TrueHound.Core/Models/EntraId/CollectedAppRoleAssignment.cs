using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedAppRoleAssignment : CollectedEntityBase
{
    public string? AppRoleId { get; set; }
    public string? PrincipalId { get; set; }
    public string? PrincipalType { get; set; }
    public string? PrincipalDisplayName { get; set; }
    public string? ResourceId { get; set; }
    public string? ResourceDisplayName { get; set; }
    public DateTime? CreatedDateTime { get; set; }
}
