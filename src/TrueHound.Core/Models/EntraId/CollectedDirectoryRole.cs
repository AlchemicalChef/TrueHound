using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedDirectoryRole : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public string? RoleTemplateId { get; set; }
}
