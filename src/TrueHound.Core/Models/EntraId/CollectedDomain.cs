using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedDomain : CollectedEntityBase
{
    public string? DomainName { get; set; }
    public string? AuthenticationType { get; set; }
    public bool? IsDefault { get; set; }
    public bool? IsVerified { get; set; }
    public List<string>? SupportedServices { get; set; }
    public JsonElement? FederationConfiguration { get; set; }
}

public class CollectedCrossTenantAccessPolicy : CollectedEntityBase
{
    public string? PartnerTenantId { get; set; }
    public JsonElement? B2bCollaborationInbound { get; set; }
    public JsonElement? B2bCollaborationOutbound { get; set; }
    public JsonElement? B2bDirectConnectInbound { get; set; }
    public JsonElement? B2bDirectConnectOutbound { get; set; }
    public JsonElement? AutomaticUserConsentSettings { get; set; }
    public bool? IsInMultiTenantOrganization { get; set; }
}

public class CollectedAuthorizationPolicy : CollectedEntityBase
{
    public bool? AllowEmailVerifiedUsersToJoinOrganization { get; set; }
    public string? AllowInvitesFrom { get; set; }
    public string? GuestUserRoleId { get; set; }
    public JsonElement? PermissionGrantPolicyIdsAssignedToDefaultUserRole { get; set; }
    public JsonElement? DefaultUserRolePermissions { get; set; }
}

public class CollectedOnPremisesSyncConfig : CollectedEntityBase
{
    public JsonElement? Features { get; set; }
    public JsonElement? Configuration { get; set; }
}
