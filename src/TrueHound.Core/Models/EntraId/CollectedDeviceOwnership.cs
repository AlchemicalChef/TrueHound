using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedDeviceRegisteredOwner : CollectedEntityBase
{
    public required string DeviceId { get; set; }
    public required string OwnerId { get; set; }
    public string? OwnerType { get; set; }
}

public class CollectedDirectoryRoleDefinition : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public bool? IsBuiltIn { get; set; }
    public bool? IsEnabled { get; set; }
    public string? TemplateId { get; set; }
    public System.Text.Json.JsonElement? RolePermissions { get; set; }
}

public class CollectedAdministrativeUnitMembership : CollectedEntityBase
{
    public required string AdministrativeUnitId { get; set; }
    public required string MemberId { get; set; }
    public string? MemberType { get; set; }
}
