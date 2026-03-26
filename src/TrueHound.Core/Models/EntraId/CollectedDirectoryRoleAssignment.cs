using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedDirectoryRoleAssignment : CollectedEntityBase
{
    public string? RoleDefinitionId { get; set; }
    public string? PrincipalId { get; set; }
    public string? DirectoryScopeId { get; set; }
}
