using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Graph;
using TrueHound.Core.Collectors;
using TrueHound.Core.Collectors.EntraId;
using TrueHound.Core.Configuration;
using TrueHound.Core.Ingestion;
using TrueHound.Core.Models.EntraId;
using TrueHound.Functions.Middleware;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(worker =>
    {
        worker.UseMiddleware<ExceptionHandlingMiddleware>();
    })
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        // Configuration
        services.Configure<TrueHoundOptions>(
            context.Configuration.GetSection(TrueHoundOptions.SectionName));
        services.Configure<KustoIngestionOptions>(
            context.Configuration.GetSection("TrueHound:Kusto"));

        // Azure Identity — DefaultAzureCredential uses Managed Identity in Azure,
        // falls back to az cli / VS credentials for local dev
        var credential = new DefaultAzureCredential();

        // Microsoft Graph client
        services.AddSingleton(_ => new GraphServiceClient(
            credential,
            ["https://graph.microsoft.com/.default"]));

        // Kusto ingestion
        services.AddSingleton<IKustoIngestionService, KustoIngestionService>();

        // Entra ID collectors
        services.AddSingleton<IEntityCollector<CollectedUser>, UserCollector>();
        services.AddSingleton<IEntityCollector<CollectedGroup>, GroupCollector>();
        services.AddSingleton<IEntityCollector<CollectedGroupMembership>, GroupMembershipCollector>();
        services.AddSingleton<IEntityCollector<CollectedApplication>, ApplicationCollector>();
        services.AddSingleton<IEntityCollector<CollectedAppRoleAssignment>, AppRoleAssignmentCollector>();
        services.AddSingleton<IEntityCollector<CollectedServicePrincipal>, ServicePrincipalCollector>();
        services.AddSingleton<IEntityCollector<CollectedDirectoryRole>, DirectoryRoleCollector>();
        services.AddSingleton<IEntityCollector<CollectedDirectoryRoleAssignment>, DirectoryRoleAssignmentCollector>();
        services.AddSingleton<IEntityCollector<CollectedDevice>, DeviceCollector>();
        services.AddSingleton<IEntityCollector<CollectedConditionalAccessPolicy>, ConditionalAccessPolicyCollector>();
        services.AddSingleton<IEntityCollector<CollectedAdministrativeUnit>, AdministrativeUnitCollector>();
        services.AddSingleton<IEntityCollector<CollectedOAuth2PermissionGrant>, OAuth2PermissionGrantCollector>();
        services.AddSingleton<IEntityCollector<CollectedPimEligibleRoleAssignment>, PimEligibleRoleAssignmentCollector>();
        services.AddSingleton<IEntityCollector<CollectedNamedLocation>, NamedLocationCollector>();
        services.AddSingleton<IEntityCollector<CollectedGroupOwner>, GroupOwnerCollector>();
        services.AddSingleton<IEntityCollector<CollectedApplicationOwner>, ApplicationOwnerCollector>();
        services.AddSingleton<IEntityCollector<CollectedServicePrincipalOwner>, ServicePrincipalOwnerCollector>();
        services.AddSingleton<IEntityCollector<CollectedSpAppRoleAssignment>, SpAppRoleAssignmentCollector>();
        services.AddSingleton<IEntityCollector<CollectedDomain>, DomainCollector>();
        services.AddSingleton<IEntityCollector<CollectedCrossTenantAccessPolicy>, CrossTenantAccessPolicyCollector>();
        services.AddSingleton<IEntityCollector<CollectedAuthorizationPolicy>, AuthorizationPolicyCollector>();
        services.AddSingleton<IEntityCollector<CollectedDeviceRegisteredOwner>, DeviceRegisteredOwnerCollector>();
        services.AddSingleton<IEntityCollector<CollectedDirectoryRoleDefinition>, DirectoryRoleDefinitionCollector>();
        services.AddSingleton<IEntityCollector<CollectedAdministrativeUnitMembership>, AdministrativeUnitMembershipCollector>();

        // Application Insights
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();
