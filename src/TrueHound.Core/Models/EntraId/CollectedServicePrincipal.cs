using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedServicePrincipal : CollectedEntityBase
{
    public string? AppId { get; set; }
    public string? DisplayName { get; set; }
    public string? ServicePrincipalType { get; set; }
    public bool? AccountEnabled { get; set; }
    public string? AppOwnerOrganizationId { get; set; }
    public string? SignInAudience { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public JsonElement? KeyCredentials { get; set; }
    public JsonElement? PasswordCredentials { get; set; }
    public List<string>? ServicePrincipalNames { get; set; }
    public List<string>? Tags { get; set; }
    public List<string>? AlternativeNames { get; set; }
    public JsonElement? AppRoles { get; set; }
    public JsonElement? Oauth2PermissionScopes { get; set; }
    public JsonElement? ReplyUrls { get; set; }
    public string? PreferredTokenSigningKeyThumbprint { get; set; }
}
