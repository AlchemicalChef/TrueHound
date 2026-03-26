using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedGroup : CollectedEntityBase
{
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public List<string>? GroupTypes { get; set; }
    public bool? SecurityEnabled { get; set; }
    public bool? MailEnabled { get; set; }
    public bool? IsAssignableToRole { get; set; }
    public string? MembershipRule { get; set; }
    public string? Visibility { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public bool? OnPremisesSyncEnabled { get; set; }
    public string? OnPremisesSecurityIdentifier { get; set; }
    public string? OnPremisesDomainName { get; set; }
    public string? OnPremisesSamAccountName { get; set; }
    public DateTime? OnPremisesLastSyncDateTime { get; set; }
    public JsonElement? WritebackConfiguration { get; set; }
    public List<string>? ResourceProvisioningOptions { get; set; }
}
