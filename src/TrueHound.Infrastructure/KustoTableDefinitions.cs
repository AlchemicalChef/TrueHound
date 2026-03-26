namespace TrueHound.Infrastructure;

public static class KustoTableDefinitions
{
    public static IReadOnlyDictionary<string, string> Tables => new Dictionary<string, string>
    {
        // ── Entra ID entity tables ──────────────────────────────────────────

        ["Users"] = ".create-merge table Users (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, UserPrincipalName: string, DisplayName: string, Mail: string, AccountEnabled: bool, UserType: string, CreatedDateTime: datetime, OnPremisesSyncEnabled: bool, OnPremisesSecurityIdentifier: string, OnPremisesSamAccountName: string, OnPremisesDomainName: string, OnPremisesImmutableId: string, OnPremisesDistinguishedName: string, OnPremisesUserPrincipalName: string, OnPremisesLastSyncDateTime: datetime, OnPremisesExtensionAttributes: dynamic, PasswordPolicies: string, LastPasswordChangeDateTime: datetime, ProxyAddresses: dynamic, LastSignInDateTime: datetime, LastNonInteractiveSignInDateTime: datetime, RawJson: dynamic)",

        ["Groups"] = ".create-merge table Groups (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, Description: string, GroupTypes: dynamic, SecurityEnabled: bool, MailEnabled: bool, IsAssignableToRole: bool, MembershipRule: string, Visibility: string, CreatedDateTime: datetime, OnPremisesSyncEnabled: bool, OnPremisesSecurityIdentifier: string, OnPremisesDomainName: string, OnPremisesSamAccountName: string, OnPremisesLastSyncDateTime: datetime, WritebackConfiguration: dynamic, ResourceProvisioningOptions: dynamic, RawJson: dynamic)",

        ["GroupMemberships"] = ".create-merge table GroupMemberships (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, GroupId: string, MemberId: string, MemberType: string, RawJson: dynamic)",

        ["Applications"] = ".create-merge table Applications (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, AppId: string, DisplayName: string, SignInAudience: string, CreatedDateTime: datetime, KeyCredentials: dynamic, PasswordCredentials: dynamic, RequiredResourceAccess: dynamic, AppRoles: dynamic, Api: dynamic, Web: dynamic, PublicClient: dynamic, IsFallbackPublicClient: bool, IdentifierUris: dynamic, RawJson: dynamic)",

        ["AppRoleAssignments"] = ".create-merge table AppRoleAssignments (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, AppRoleId: string, PrincipalId: string, PrincipalType: string, PrincipalDisplayName: string, ResourceId: string, ResourceDisplayName: string, CreatedDateTime: datetime, RawJson: dynamic)",

        ["ServicePrincipals"] = ".create-merge table ServicePrincipals (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, AppId: string, DisplayName: string, ServicePrincipalType: string, AccountEnabled: bool, AppOwnerOrganizationId: string, SignInAudience: string, CreatedDateTime: datetime, KeyCredentials: dynamic, PasswordCredentials: dynamic, ServicePrincipalNames: dynamic, Tags: dynamic, AlternativeNames: dynamic, AppRoles: dynamic, Oauth2PermissionScopes: dynamic, ReplyUrls: dynamic, PreferredTokenSigningKeyThumbprint: string, RawJson: dynamic)",

        ["DirectoryRoles"] = ".create-merge table DirectoryRoles (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, Description: string, RoleTemplateId: string, RawJson: dynamic)",

        ["DirectoryRoleAssignments"] = ".create-merge table DirectoryRoleAssignments (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, RoleDefinitionId: string, PrincipalId: string, DirectoryScopeId: string, RawJson: dynamic)",

        ["Devices"] = ".create-merge table Devices (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, DeviceId: string, OperatingSystem: string, OperatingSystemVersion: string, TrustType: string, AccountEnabled: bool, IsCompliant: bool, IsManaged: bool, ApproximateLastSignInDateTime: datetime, OnPremisesSyncEnabled: bool, OnPremisesSecurityIdentifier: string, RawJson: dynamic)",

        ["ConditionalAccessPolicies"] = ".create-merge table ConditionalAccessPolicies (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, State: string, Conditions: dynamic, GrantControls: dynamic, SessionControls: dynamic, CreatedDateTime: datetime, ModifiedDateTime: datetime, RawJson: dynamic)",

        ["AdministrativeUnits"] = ".create-merge table AdministrativeUnits (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, Description: string, IsMemberManagementRestricted: bool, RawJson: dynamic)",

        ["OAuth2PermissionGrants"] = ".create-merge table OAuth2PermissionGrants (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, ClientId: string, ConsentType: string, PrincipalId: string, ResourceId: string, Scope: string, RawJson: dynamic)",

        ["NamedLocations"] = ".create-merge table NamedLocations (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, LocationType: string, IsTrusted: bool, CountriesAndRegions: dynamic, IpRanges: dynamic, RawJson: dynamic)",

        ["PimEligibleRoleAssignments"] = ".create-merge table PimEligibleRoleAssignments (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, RoleDefinitionId: string, PrincipalId: string, DirectoryScopeId: string, MemberType: string, StartDateTime: datetime, EndDateTime: datetime, RawJson: dynamic)",

        ["GroupOwners"] = ".create-merge table GroupOwners (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, GroupId: string, OwnerId: string, OwnerType: string, RawJson: dynamic)",

        ["ApplicationOwners"] = ".create-merge table ApplicationOwners (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, ApplicationId: string, OwnerId: string, OwnerType: string, RawJson: dynamic)",

        ["ServicePrincipalOwners"] = ".create-merge table ServicePrincipalOwners (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, ServicePrincipalId: string, OwnerId: string, OwnerType: string, RawJson: dynamic)",

        ["SpAppRoleAssignments"] = ".create-merge table SpAppRoleAssignments (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, ServicePrincipalId: string, ServicePrincipalDisplayName: string, AppRoleId: string, ResourceId: string, ResourceDisplayName: string, CreatedDateTime: datetime, RawJson: dynamic)",

        ["Domains"] = ".create-merge table Domains (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DomainName: string, AuthenticationType: string, IsDefault: bool, IsVerified: bool, SupportedServices: dynamic, FederationConfiguration: dynamic, RawJson: dynamic)",

        ["CrossTenantAccessPolicies"] = ".create-merge table CrossTenantAccessPolicies (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, PartnerTenantId: string, B2bCollaborationInbound: dynamic, B2bCollaborationOutbound: dynamic, B2bDirectConnectInbound: dynamic, B2bDirectConnectOutbound: dynamic, AutomaticUserConsentSettings: dynamic, IsInMultiTenantOrganization: bool, RawJson: dynamic)",

        ["AuthorizationPolicies"] = ".create-merge table AuthorizationPolicies (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, AllowEmailVerifiedUsersToJoinOrganization: bool, AllowInvitesFrom: string, GuestUserRoleId: string, PermissionGrantPolicyIdsAssignedToDefaultUserRole: dynamic, DefaultUserRolePermissions: dynamic, RawJson: dynamic)",

        ["OnPremisesSyncConfigs"] = ".create-merge table OnPremisesSyncConfigs (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, Features: dynamic, Configuration: dynamic, RawJson: dynamic)",

        ["DeviceRegisteredOwners"] = ".create-merge table DeviceRegisteredOwners (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DeviceId: string, OwnerId: string, OwnerType: string, RawJson: dynamic)",

        ["DirectoryRoleDefinitions"] = ".create-merge table DirectoryRoleDefinitions (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, DisplayName: string, Description: string, IsBuiltIn: bool, IsEnabled: bool, TemplateId: string, RolePermissions: dynamic, RawJson: dynamic)",

        ["AdministrativeUnitMemberships"] = ".create-merge table AdministrativeUnitMemberships (CollectionTimestamp: datetime, RunId: string, TenantId: string, Id: string, AdministrativeUnitId: string, MemberId: string, MemberType: string, RawJson: dynamic)",

        // ── Operational tables ───────────────────────────────────────────────

        ["CollectionRuns"] = ".create-merge table CollectionRuns (RunId: string, TenantId: string, StartedAt: datetime, CompletedAt: datetime, TotalRecords: int, TotalErrors: int, Success: bool, ResultsJson: dynamic)",

        ["CollectionErrors"] = ".create-merge table CollectionErrors (CollectionTimestamp: datetime, RunId: string, TenantId: string, EntityType: string, EntityId: string, ErrorMessage: string, RawJson: dynamic)"
    };

    private static string BuildMapping(string tableName, params (string Column, string Path, string Type)[] columns)
    {
        var mappings = string.Join(",\n  ",
            columns.Select(c => $$"""{"column": "{{c.Column}}", "path": "$.{{c.Path}}", "datatype": "{{c.Type}}"}"""));
        return $".create-or-alter table {tableName} ingestion json mapping '{tableName}_Mapping'\n```\n[\n  {mappings}\n]\n```";
    }

    private static readonly (string, string, string)[] CommonPrefix =
    [
        ("CollectionTimestamp", "CollectionTimestamp", "datetime"),
        ("RunId", "RunId", "string"),
        ("TenantId", "TenantId", "string"),
        ("Id", "Id", "string")
    ];

    public static IReadOnlyDictionary<string, string> Mappings => new Dictionary<string, string>
    {
        // ── Entra ID entity mappings ────────────────────────────────────────

        ["Users_Mapping"] = BuildMapping("Users",
            [.. CommonPrefix,
            ("UserPrincipalName", "UserPrincipalName", "string"),
            ("DisplayName", "DisplayName", "string"),
            ("Mail", "Mail", "string"),
            ("AccountEnabled", "AccountEnabled", "bool"),
            ("UserType", "UserType", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("OnPremisesSyncEnabled", "OnPremisesSyncEnabled", "bool"),
            ("OnPremisesSecurityIdentifier", "OnPremisesSecurityIdentifier", "string"),
            ("OnPremisesSamAccountName", "OnPremisesSamAccountName", "string"),
            ("OnPremisesDomainName", "OnPremisesDomainName", "string"),
            ("OnPremisesImmutableId", "OnPremisesImmutableId", "string"),
            ("OnPremisesDistinguishedName", "OnPremisesDistinguishedName", "string"),
            ("OnPremisesUserPrincipalName", "OnPremisesUserPrincipalName", "string"),
            ("OnPremisesLastSyncDateTime", "OnPremisesLastSyncDateTime", "datetime"),
            ("OnPremisesExtensionAttributes", "OnPremisesExtensionAttributes", "dynamic"),
            ("PasswordPolicies", "PasswordPolicies", "string"),
            ("LastPasswordChangeDateTime", "LastPasswordChangeDateTime", "datetime"),
            ("ProxyAddresses", "ProxyAddresses", "dynamic"),
            ("LastSignInDateTime", "LastSignInDateTime", "datetime"),
            ("LastNonInteractiveSignInDateTime", "LastNonInteractiveSignInDateTime", "datetime"),
            ("RawJson", "RawJson", "dynamic")]),

        ["Groups_Mapping"] = BuildMapping("Groups",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("Description", "Description", "string"),
            ("GroupTypes", "GroupTypes", "dynamic"),
            ("SecurityEnabled", "SecurityEnabled", "bool"),
            ("MailEnabled", "MailEnabled", "bool"),
            ("IsAssignableToRole", "IsAssignableToRole", "bool"),
            ("MembershipRule", "MembershipRule", "string"),
            ("Visibility", "Visibility", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("OnPremisesSyncEnabled", "OnPremisesSyncEnabled", "bool"),
            ("OnPremisesSecurityIdentifier", "OnPremisesSecurityIdentifier", "string"),
            ("OnPremisesDomainName", "OnPremisesDomainName", "string"),
            ("OnPremisesSamAccountName", "OnPremisesSamAccountName", "string"),
            ("OnPremisesLastSyncDateTime", "OnPremisesLastSyncDateTime", "datetime"),
            ("WritebackConfiguration", "WritebackConfiguration", "dynamic"),
            ("ResourceProvisioningOptions", "ResourceProvisioningOptions", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["GroupMemberships_Mapping"] = BuildMapping("GroupMemberships",
            [.. CommonPrefix,
            ("GroupId", "GroupId", "string"),
            ("MemberId", "MemberId", "string"),
            ("MemberType", "MemberType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["Applications_Mapping"] = BuildMapping("Applications",
            [.. CommonPrefix,
            ("AppId", "AppId", "string"),
            ("DisplayName", "DisplayName", "string"),
            ("SignInAudience", "SignInAudience", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("KeyCredentials", "KeyCredentials", "dynamic"),
            ("PasswordCredentials", "PasswordCredentials", "dynamic"),
            ("RequiredResourceAccess", "RequiredResourceAccess", "dynamic"),
            ("AppRoles", "AppRoles", "dynamic"),
            ("Api", "Api", "dynamic"),
            ("Web", "Web", "dynamic"),
            ("PublicClient", "PublicClient", "dynamic"),
            ("IsFallbackPublicClient", "IsFallbackPublicClient", "bool"),
            ("IdentifierUris", "IdentifierUris", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["AppRoleAssignments_Mapping"] = BuildMapping("AppRoleAssignments",
            [.. CommonPrefix,
            ("AppRoleId", "AppRoleId", "string"),
            ("PrincipalId", "PrincipalId", "string"),
            ("PrincipalType", "PrincipalType", "string"),
            ("PrincipalDisplayName", "PrincipalDisplayName", "string"),
            ("ResourceId", "ResourceId", "string"),
            ("ResourceDisplayName", "ResourceDisplayName", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("RawJson", "RawJson", "dynamic")]),

        ["ServicePrincipals_Mapping"] = BuildMapping("ServicePrincipals",
            [.. CommonPrefix,
            ("AppId", "AppId", "string"),
            ("DisplayName", "DisplayName", "string"),
            ("ServicePrincipalType", "ServicePrincipalType", "string"),
            ("AccountEnabled", "AccountEnabled", "bool"),
            ("AppOwnerOrganizationId", "AppOwnerOrganizationId", "string"),
            ("SignInAudience", "SignInAudience", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("KeyCredentials", "KeyCredentials", "dynamic"),
            ("PasswordCredentials", "PasswordCredentials", "dynamic"),
            ("ServicePrincipalNames", "ServicePrincipalNames", "dynamic"),
            ("Tags", "Tags", "dynamic"),
            ("AlternativeNames", "AlternativeNames", "dynamic"),
            ("AppRoles", "AppRoles", "dynamic"),
            ("Oauth2PermissionScopes", "Oauth2PermissionScopes", "dynamic"),
            ("ReplyUrls", "ReplyUrls", "dynamic"),
            ("PreferredTokenSigningKeyThumbprint", "PreferredTokenSigningKeyThumbprint", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["DirectoryRoles_Mapping"] = BuildMapping("DirectoryRoles",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("Description", "Description", "string"),
            ("RoleTemplateId", "RoleTemplateId", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["DirectoryRoleAssignments_Mapping"] = BuildMapping("DirectoryRoleAssignments",
            [.. CommonPrefix,
            ("RoleDefinitionId", "RoleDefinitionId", "string"),
            ("PrincipalId", "PrincipalId", "string"),
            ("DirectoryScopeId", "DirectoryScopeId", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["Devices_Mapping"] = BuildMapping("Devices",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("DeviceId", "DeviceId", "string"),
            ("OperatingSystem", "OperatingSystem", "string"),
            ("OperatingSystemVersion", "OperatingSystemVersion", "string"),
            ("TrustType", "TrustType", "string"),
            ("AccountEnabled", "AccountEnabled", "bool"),
            ("IsCompliant", "IsCompliant", "bool"),
            ("IsManaged", "IsManaged", "bool"),
            ("ApproximateLastSignInDateTime", "ApproximateLastSignInDateTime", "datetime"),
            ("OnPremisesSyncEnabled", "OnPremisesSyncEnabled", "bool"),
            ("OnPremisesSecurityIdentifier", "OnPremisesSecurityIdentifier", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["ConditionalAccessPolicies_Mapping"] = BuildMapping("ConditionalAccessPolicies",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("State", "State", "string"),
            ("Conditions", "Conditions", "dynamic"),
            ("GrantControls", "GrantControls", "dynamic"),
            ("SessionControls", "SessionControls", "dynamic"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("ModifiedDateTime", "ModifiedDateTime", "datetime"),
            ("RawJson", "RawJson", "dynamic")]),

        ["AdministrativeUnits_Mapping"] = BuildMapping("AdministrativeUnits",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("Description", "Description", "string"),
            ("IsMemberManagementRestricted", "IsMemberManagementRestricted", "bool"),
            ("RawJson", "RawJson", "dynamic")]),

        ["OAuth2PermissionGrants_Mapping"] = BuildMapping("OAuth2PermissionGrants",
            [.. CommonPrefix,
            ("ClientId", "ClientId", "string"),
            ("ConsentType", "ConsentType", "string"),
            ("PrincipalId", "PrincipalId", "string"),
            ("ResourceId", "ResourceId", "string"),
            ("Scope", "Scope", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["NamedLocations_Mapping"] = BuildMapping("NamedLocations",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("LocationType", "LocationType", "string"),
            ("IsTrusted", "IsTrusted", "bool"),
            ("CountriesAndRegions", "CountriesAndRegions", "dynamic"),
            ("IpRanges", "IpRanges", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["PimEligibleRoleAssignments_Mapping"] = BuildMapping("PimEligibleRoleAssignments",
            [.. CommonPrefix,
            ("RoleDefinitionId", "RoleDefinitionId", "string"),
            ("PrincipalId", "PrincipalId", "string"),
            ("DirectoryScopeId", "DirectoryScopeId", "string"),
            ("MemberType", "MemberType", "string"),
            ("StartDateTime", "StartDateTime", "datetime"),
            ("EndDateTime", "EndDateTime", "datetime"),
            ("RawJson", "RawJson", "dynamic")]),

        ["GroupOwners_Mapping"] = BuildMapping("GroupOwners",
            [.. CommonPrefix,
            ("GroupId", "GroupId", "string"),
            ("OwnerId", "OwnerId", "string"),
            ("OwnerType", "OwnerType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["ApplicationOwners_Mapping"] = BuildMapping("ApplicationOwners",
            [.. CommonPrefix,
            ("ApplicationId", "ApplicationId", "string"),
            ("OwnerId", "OwnerId", "string"),
            ("OwnerType", "OwnerType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["ServicePrincipalOwners_Mapping"] = BuildMapping("ServicePrincipalOwners",
            [.. CommonPrefix,
            ("ServicePrincipalId", "ServicePrincipalId", "string"),
            ("OwnerId", "OwnerId", "string"),
            ("OwnerType", "OwnerType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["SpAppRoleAssignments_Mapping"] = BuildMapping("SpAppRoleAssignments",
            [.. CommonPrefix,
            ("ServicePrincipalId", "ServicePrincipalId", "string"),
            ("ServicePrincipalDisplayName", "ServicePrincipalDisplayName", "string"),
            ("AppRoleId", "AppRoleId", "string"),
            ("ResourceId", "ResourceId", "string"),
            ("ResourceDisplayName", "ResourceDisplayName", "string"),
            ("CreatedDateTime", "CreatedDateTime", "datetime"),
            ("RawJson", "RawJson", "dynamic")]),

        ["Domains_Mapping"] = BuildMapping("Domains",
            [.. CommonPrefix,
            ("DomainName", "DomainName", "string"),
            ("AuthenticationType", "AuthenticationType", "string"),
            ("IsDefault", "IsDefault", "bool"),
            ("IsVerified", "IsVerified", "bool"),
            ("SupportedServices", "SupportedServices", "dynamic"),
            ("FederationConfiguration", "FederationConfiguration", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["CrossTenantAccessPolicies_Mapping"] = BuildMapping("CrossTenantAccessPolicies",
            [.. CommonPrefix,
            ("PartnerTenantId", "PartnerTenantId", "string"),
            ("B2bCollaborationInbound", "B2bCollaborationInbound", "dynamic"),
            ("B2bCollaborationOutbound", "B2bCollaborationOutbound", "dynamic"),
            ("B2bDirectConnectInbound", "B2bDirectConnectInbound", "dynamic"),
            ("B2bDirectConnectOutbound", "B2bDirectConnectOutbound", "dynamic"),
            ("AutomaticUserConsentSettings", "AutomaticUserConsentSettings", "dynamic"),
            ("IsInMultiTenantOrganization", "IsInMultiTenantOrganization", "bool"),
            ("RawJson", "RawJson", "dynamic")]),

        ["AuthorizationPolicies_Mapping"] = BuildMapping("AuthorizationPolicies",
            [.. CommonPrefix,
            ("AllowEmailVerifiedUsersToJoinOrganization", "AllowEmailVerifiedUsersToJoinOrganization", "bool"),
            ("AllowInvitesFrom", "AllowInvitesFrom", "string"),
            ("GuestUserRoleId", "GuestUserRoleId", "string"),
            ("PermissionGrantPolicyIdsAssignedToDefaultUserRole", "PermissionGrantPolicyIdsAssignedToDefaultUserRole", "dynamic"),
            ("DefaultUserRolePermissions", "DefaultUserRolePermissions", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["OnPremisesSyncConfigs_Mapping"] = BuildMapping("OnPremisesSyncConfigs",
            [.. CommonPrefix,
            ("Features", "Features", "dynamic"),
            ("Configuration", "Configuration", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["DeviceRegisteredOwners_Mapping"] = BuildMapping("DeviceRegisteredOwners",
            [.. CommonPrefix,
            ("DeviceId", "DeviceId", "string"),
            ("OwnerId", "OwnerId", "string"),
            ("OwnerType", "OwnerType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        ["DirectoryRoleDefinitions_Mapping"] = BuildMapping("DirectoryRoleDefinitions",
            [.. CommonPrefix,
            ("DisplayName", "DisplayName", "string"),
            ("Description", "Description", "string"),
            ("IsBuiltIn", "IsBuiltIn", "bool"),
            ("IsEnabled", "IsEnabled", "bool"),
            ("TemplateId", "TemplateId", "string"),
            ("RolePermissions", "RolePermissions", "dynamic"),
            ("RawJson", "RawJson", "dynamic")]),

        ["AdministrativeUnitMemberships_Mapping"] = BuildMapping("AdministrativeUnitMemberships",
            [.. CommonPrefix,
            ("AdministrativeUnitId", "AdministrativeUnitId", "string"),
            ("MemberId", "MemberId", "string"),
            ("MemberType", "MemberType", "string"),
            ("RawJson", "RawJson", "dynamic")]),

        // ── Operational table mappings ──────────────────────────────────────

        ["CollectionRuns_Mapping"] = BuildMapping("CollectionRuns",
            [("RunId", "RunId", "string"),
            ("TenantId", "TenantId", "string"),
            ("StartedAt", "StartedAt", "datetime"),
            ("CompletedAt", "CompletedAt", "datetime"),
            ("TotalRecords", "TotalRecords", "int"),
            ("TotalErrors", "TotalErrors", "int"),
            ("Success", "Success", "bool"),
            ("ResultsJson", "ResultsJson", "dynamic")]),

        ["CollectionErrors_Mapping"] = BuildMapping("CollectionErrors",
            [("CollectionTimestamp", "CollectionTimestamp", "datetime"),
            ("RunId", "RunId", "string"),
            ("TenantId", "TenantId", "string"),
            ("EntityType", "EntityType", "string"),
            ("EntityId", "EntityId", "string"),
            ("ErrorMessage", "ErrorMessage", "string"),
            ("RawJson", "RawJson", "dynamic")])
    };
}
