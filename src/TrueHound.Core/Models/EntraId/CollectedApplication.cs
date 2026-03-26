using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedApplication : CollectedEntityBase
{
    public string? AppId { get; set; }
    public string? DisplayName { get; set; }
    public string? SignInAudience { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public JsonElement? KeyCredentials { get; set; }
    public JsonElement? PasswordCredentials { get; set; }
    public JsonElement? RequiredResourceAccess { get; set; }
    public JsonElement? AppRoles { get; set; }
    public JsonElement? Api { get; set; }
    public JsonElement? Web { get; set; }
    public JsonElement? PublicClient { get; set; }
    public bool? IsFallbackPublicClient { get; set; }
    public List<string>? IdentifierUris { get; set; }
}
