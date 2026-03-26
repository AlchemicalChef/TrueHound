using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

/// <summary>
/// Represents an app role assignment that a service principal HOLDS on another resource.
/// This is the inverse of AppRoleAssignment (appRoleAssignedTo) — it answers
/// "what permissions does this SP have?" rather than "who has access to this SP?"
/// </summary>
public class CollectedSpAppRoleAssignment : CollectedEntityBase
{
    public required string ServicePrincipalId { get; set; }
    public string? ServicePrincipalDisplayName { get; set; }
    public string? AppRoleId { get; set; }
    public string? ResourceId { get; set; }
    public string? ResourceDisplayName { get; set; }
    public DateTime? CreatedDateTime { get; set; }
}
