using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedAdministrativeUnit : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public bool? IsMemberManagementRestricted { get; set; }
}
