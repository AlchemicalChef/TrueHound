# TrueHound

Defensive Azure security tool that continuously enumerates Entra ID and Azure RM objects into Azure Data Explorer (Kusto) for point-in-time security analysis, attack path mapping, and drift detection.

Built as serverless Azure Functions (C# .NET 8) with Durable Functions orchestration and Managed Identity authentication.

## What It Collects

TrueHound runs on a configurable schedule (default: every 4 hours) or on-demand via HTTP trigger, fanning out 24 parallel collectors that enumerate your entire Entra ID tenant.

### Entra ID Objects

| Collector | Graph API Endpoint | Security Purpose |
|---|---|---|
| Users | `/users` | Stale accounts, password hygiene, on-prem sync correlation |
| Groups | `/groups` | Role-assignable groups, public groups, synced group escalation |
| Group Memberships | `/groups/{id}/members` | Privilege path mapping |
| Group Owners | `/groups/{id}/owners` | Ownership-based escalation detection |
| Applications | `/applications` | Credential hygiene, consent scope analysis, implicit flow detection |
| Application Owners | `/applications/{id}/owners` | App takeover via ownership |
| Service Principals | `/servicePrincipals` | SPN enumeration, managed identity mapping, external app detection |
| SP Owners | `/servicePrincipals/{id}/owners` | SP takeover via ownership |
| SP App Role Assignments (outgoing) | `/servicePrincipals/{id}/appRoleAssignments` | What permissions each SP/MI holds |
| App Role Assignments (incoming) | `/servicePrincipals/{id}/appRoleAssignedTo` | Who has access to each resource |
| Directory Roles | `/directoryRoles` | Activated role inventory |
| Directory Role Assignments | `/roleManagement/directory/roleAssignments` | Active privilege mapping |
| Directory Role Definitions | `/roleManagement/directory/roleDefinitions` | Custom role analysis |
| PIM Eligible Role Assignments | `/roleManagement/directory/roleEligibilityScheduleInstances` | Just-in-time privilege mapping |
| Devices | `/devices` | Compliance state, hybrid join, on-prem SID correlation |
| Device Registered Owners | `/devices/{id}/registeredOwners` | Device-to-user attack paths |
| Conditional Access Policies | `/identity/conditionalAccess/policies` | CA gap analysis |
| Named Locations | `/identity/conditionalAccess/namedLocations` | Resolve CA policy location conditions |
| Administrative Units | `/directory/administrativeUnits` | Scoped admin boundaries |
| AU Memberships | `/directory/administrativeUnits/{id}/members` | AU scope analysis |
| OAuth2 Permission Grants | `/oauth2PermissionGrants` | Consent grant abuse detection |
| Domains | `/domains` + federation config | Golden SAML detection |
| Cross-Tenant Access Policies | `/policies/crossTenantAccessPolicy/partners` | B2B trust analysis |
| Authorization Policy | `/policies/authorizationPolicy` | Tenant-wide consent and guest settings |

### Key Properties Collected

TrueHound goes beyond basic enumeration. Each object type captures security-relevant properties:

- **Users**: Full on-prem sync data (SAM, DN, domain, immutableId, extensionAttributes), passwordPolicies, lastPasswordChangeDateTime, proxyAddresses, signInActivity
- **Service Principals**: servicePrincipalNames (Kerberoasting), tags (App Proxy detection), appRoles, oauth2PermissionScopes, alternativeNames (MI resource mapping), tokenSigningKeyThumbprint
- **Applications**: appRoles, api scopes, web/publicClient redirect URIs, isFallbackPublicClient (ROPC/device code flow), identifierUris
- **Groups**: On-prem SID, visibility (public = self-join), writebackConfiguration, resourceProvisioningOptions (Teams)

Every record includes `CollectionTimestamp`, `RunId`, `TenantId`, and `RawJson` (full API response with credentials sanitized) for complete auditability.

## Architecture

```
Timer (4h) / HTTP POST
        |
        v
  CollectionOrchestrator (Durable Functions fan-out/fan-in)
        |
        +---> 24 parallel Activity Functions
        |         |
        |         +---> IEntityCollector<T> (Graph API pagination via IAsyncEnumerable)
        |         |
        |         +---> KustoIngestionService (managed streaming ingest)
        |         |
        |         +---> Returns lightweight CollectionResult to orchestrator
        |
        v
  CollectionSummary (counts, errors, duration per entity type)
```

- **Durable Functions** orchestrator with retry policies (3 attempts, exponential backoff)
- **IAsyncEnumerable** batched pagination keeps memory bounded regardless of tenant size
- **Managed Identity** for all authentication (Graph API, Kusto, Storage)
- **Direct Kusto SDK ingestion** inside activities (not output bindings) to avoid Durable Functions history bloat
- **RawJson sanitization** strips `keyCredentials` and `passwordCredentials` from Application/SP raw data before Kusto ingestion

## Shipped Detection Queries

TrueHound includes 10 KQL detection functions and 11 materialized views in `scripts/detections.kql`:

| Detection | MITRE ATT&CK |
|---|---|
| `TH_StalePrivilegedAccounts` — privileged users with no sign-in in 90+ days | T1078.004 |
| `TH_OverprivilegedServicePrincipals` — SPs with Global Admin or App Admin | T1098.001 |
| `TH_ExpiringAppCredentials` — apps with expired or soon-expiring credentials | T1098.001 |
| `TH_DangerousConsentGrants` — admin consent for Mail.ReadWrite, Files.ReadWrite.All, etc. | T1098.003 |
| `TH_GuestUsersWithRoles` — guest users holding directory roles | T1078.004 |
| `TH_PublicRoleAssignableGroups` — public groups that can be assigned to roles | T1078.004 |
| `TH_SyncedGroupsWithRoles` — on-prem synced groups with cloud role assignments | T1484 |
| `TH_FederatedDomains` — domains configured for federation (Golden SAML surface) | T1484.002 |
| `TH_ExternalSPsWithCredentials` — SPs owned by external orgs with active credentials | T1199 |
| `TH_ShadowAdmins` — users who own SPs that hold high-privilege roles | T1098 |

## Prerequisites

- Azure subscription
- .NET 8 SDK
- Azure Functions Core Tools v4
- Entra ID tenant with the following **application permissions** (admin consent required):

```
Directory.Read.All
Application.Read.All
RoleManagement.Read.All
Policy.Read.All
Device.Read.All
User.Read.All
Group.Read.All
AuditLog.Read.All
```

## Quick Start

### 1. Deploy Infrastructure

```bash
az group create -n rg-truehound -l eastus2

az deployment group create \
  -g rg-truehound \
  --template-file infra/main.bicep \
  --parameters @infra/parameters/dev.bicepparam
```

This provisions:
- Azure Data Explorer cluster with streaming ingestion + disk encryption
- Function App on Elastic Premium (EP1) with system-assigned managed identity
- Storage account with MI-based access (no keys)
- Log Analytics + Application Insights with diagnostic settings
- RBAC: Kusto Database Ingestor, Storage Blob Data Owner, Queue/Table Contributor

### 2. Grant Graph API Permissions

Graph API application permissions cannot be assigned via Bicep. After deployment:

```powershell
# Get the Function App managed identity object ID
$miObjectId = (Get-AzFunctionApp -ResourceGroupName rg-truehound -Name <func-app-name>).IdentityPrincipalId

# Grant permissions using Microsoft Graph PowerShell
Connect-MgGraph -Scopes "AppRoleAssignment.ReadWrite.All"
$graphSp = Get-MgServicePrincipal -Filter "appId eq '00000003-0000-0000-c000-000000000000'"

# Repeat for each permission
$permission = $graphSp.AppRoles | Where-Object { $_.Value -eq "Directory.Read.All" }
New-MgServicePrincipalAppRoleAssignment -ServicePrincipalId $miObjectId `
  -PrincipalId $miObjectId -ResourceId $graphSp.Id -AppRoleId $permission.Id
```

### 3. Create Kusto Tables

```bash
# Run against your ADX cluster
Kusto.Cli https://<cluster>.<region>.kusto.windows.net/TrueHound \
  -script:scripts/create-kusto-tables.kql

# Then deploy detection queries
Kusto.Cli https://<cluster>.<region>.kusto.windows.net/TrueHound \
  -script:scripts/detections.kql
```

### 4. Publish and Configure

```bash
# Set your tenant ID
az functionapp config appsettings set \
  -g rg-truehound -n <func-app-name> \
  --settings AZURE_TENANT_ID=<your-tenant-id>

# Publish
dotnet publish src/TrueHound.Functions -c Release -o publish
cd publish && func azure functionapp publish <func-app-name>
```

### 5. Trigger a Collection

```bash
# On-demand via HTTP
curl -X POST https://<func-app-name>.azurewebsites.net/api/collection/start \
  -H "x-functions-key: <function-key>"

# Or wait for the timer (default: every 4 hours)
```

## Local Development

```bash
# Ensure Azure CLI is authenticated
az login

# Configure local.settings.json with your Kusto cluster details
# Then run
func start
```

The tool uses `DefaultAzureCredential` which falls back to Azure CLI credentials for local development.

## Project Structure

```
TrueHound/
├── src/
│   ├── TrueHound.Functions/        # Azure Functions (triggers, orchestrator, activities)
│   ├── TrueHound.Core/             # Domain logic (collectors, models, ingestion)
│   └── TrueHound.Infrastructure/   # Kusto schema management
├── tests/
│   ├── TrueHound.Core.Tests/
│   └── TrueHound.Functions.Tests/
├── infra/                           # Bicep IaC (ADX, Functions, storage, MI roles)
├── scripts/
│   ├── create-kusto-tables.kql      # Table definitions + ingestion mappings
│   ├── detections.kql               # Security detection queries + materialized views
│   └── deploy.ps1                   # Deployment helper
└── .github/workflows/               # CI/CD
```

## Configuration

| Setting | Default | Description |
|---|---|---|
| `AZURE_TENANT_ID` | (required) | Target Entra ID tenant |
| `TrueHound:Kusto:ClusterUri` | (required) | ADX cluster URI |
| `TrueHound:Kusto:IngestionUri` | (required) | ADX ingestion URI |
| `TrueHound:Kusto:Database` | `TrueHound` | ADX database name |
| `TrueHound:Kusto:BatchSize` | `1000` | Records per ingestion batch |
| `TrueHound:Collection:TimerSchedule` | `0 0 */4 * * *` | NCRONTAB collection schedule |

## Security Design

- **No secrets stored anywhere** — Managed Identity for Graph API, Kusto, and Storage
- **Credential sanitization** — `keyCredentials` and `passwordCredentials` are stripped from RawJson before Kusto ingestion
- **MI-based storage** — No storage account keys in deployment artifacts
- **Network restrictions** — Storage account defaults to deny with Azure Services bypass
- **Disk encryption** — ADX cluster has double encryption enabled
- **Least privilege** — Function App MI gets only Kusto Database Ingestor (no Viewer/Admin)
- **Duplicate run guard** — Timer trigger checks for running instances before starting
- **Pinned dependencies** — All NuGet packages pinned to exact versions

## Roadmap

- [ ] **Phase 3: Azure RM collectors** — Subscriptions, RBAC, Key Vaults, VMs, Storage Accounts
- [ ] **Delta queries** — Collect only changes after initial full snapshot
- [ ] **Attack path analysis** — KQL-based graph traversal for shortest-path-to-Global-Admin
- [ ] **Multi-tenant support** — Fan out per tenant at the top level
- [ ] **Authentication methods collection** — Per-user MFA method inventory

## License

Internal organizational use. Not for redistribution.
