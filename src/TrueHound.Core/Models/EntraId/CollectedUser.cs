using System.Text.Json;
using TrueHound.Core.Models.Common;

namespace TrueHound.Core.Models.EntraId;

public class CollectedUser : CollectedEntityBase
{
    public string? UserPrincipalName { get; set; }
    public string? DisplayName { get; set; }
    public string? Mail { get; set; }
    public bool? AccountEnabled { get; set; }
    public string? UserType { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public bool? OnPremisesSyncEnabled { get; set; }
    public string? OnPremisesSecurityIdentifier { get; set; }
    public string? OnPremisesSamAccountName { get; set; }
    public string? OnPremisesDomainName { get; set; }
    public string? OnPremisesImmutableId { get; set; }
    public string? OnPremisesDistinguishedName { get; set; }
    public string? OnPremisesUserPrincipalName { get; set; }
    public DateTime? OnPremisesLastSyncDateTime { get; set; }
    public JsonElement? OnPremisesExtensionAttributes { get; set; }
    public string? PasswordPolicies { get; set; }
    public DateTime? LastPasswordChangeDateTime { get; set; }
    public JsonElement? ProxyAddresses { get; set; }
    public DateTime? LastSignInDateTime { get; set; }
    public DateTime? LastNonInteractiveSignInDateTime { get; set; }
}
