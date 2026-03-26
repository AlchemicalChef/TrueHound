using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedPimEligibleRoleAssignment : CollectedEntityBase
{
    public string? RoleDefinitionId { get; set; }
    public string? PrincipalId { get; set; }
    public string? DirectoryScopeId { get; set; }
    public string? MemberType { get; set; }
    public DateTime? StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
}
