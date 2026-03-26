targetScope = 'resourceGroup'

@description('Base name for all resources')
param baseName string = 'truehound'

@description('Azure region for deployment')
param location string = resourceGroup().location

@description('Environment (dev, staging, prod)')
@allowed(['dev', 'staging', 'prod'])
param environment string = 'dev'

@description('ADX cluster SKU')
param kustoSkuName string = 'Standard_E2ads_v5'

@description('ADX cluster SKU tier')
param kustoSkuTier string = 'Standard'

@description('Function App plan SKU')
param functionPlanSku string = 'EP1'

var uniqueSuffix = uniqueString(resourceGroup().id, baseName)
var names = {
  kustoCluster: 'adx${replace(baseName, '-', '')}${uniqueSuffix}'
  kustoDatabase: 'TrueHound'
  functionApp: 'func-${baseName}-${environment}-${uniqueSuffix}'
  appServicePlan: 'asp-${baseName}-${environment}'
  storageAccount: 'st${replace(baseName, '-', '')}${uniqueSuffix}'
  logAnalytics: 'law-${baseName}-${environment}'
  appInsights: 'ai-${baseName}-${environment}'
}

// Storage account for Durable Functions (MI-based, no keys)
module storage 'modules/storage-account.bicep' = {
  name: 'storage-deployment'
  params: {
    name: names.storageAccount
    location: location
  }
}

// Log Analytics + Application Insights
module logAnalytics 'modules/log-analytics.bicep' = {
  name: 'log-analytics-deployment'
  params: {
    workspaceName: names.logAnalytics
    appInsightsName: names.appInsights
    location: location
  }
}

// Azure Data Explorer cluster + database
module kusto 'modules/kusto-cluster.bicep' = {
  name: 'kusto-deployment'
  params: {
    clusterName: names.kustoCluster
    databaseName: names.kustoDatabase
    location: location
    skuName: kustoSkuName
    skuTier: kustoSkuTier
    logAnalyticsWorkspaceId: logAnalytics.outputs.workspaceId
  }
}

// Function App + App Service Plan (MI-based storage, no key-based connection strings)
module functionApp 'modules/function-app.bicep' = {
  name: 'function-app-deployment'
  params: {
    functionAppName: names.functionApp
    appServicePlanName: names.appServicePlan
    location: location
    planSku: functionPlanSku
    storageAccountName: storage.outputs.storageAccountName
    appInsightsConnectionString: logAnalytics.outputs.appInsightsConnectionString
    kustoClusterUri: kusto.outputs.clusterUri
    kustoIngestionUri: kusto.outputs.ingestionUri
    kustoDatabaseName: names.kustoDatabase
    logAnalyticsWorkspaceId: logAnalytics.outputs.workspaceId
  }
}

// Role assignments for Function App managed identity (Kusto + Storage RBAC)
module roles 'modules/managed-identity.bicep' = {
  name: 'role-assignments-deployment'
  params: {
    functionAppPrincipalId: functionApp.outputs.principalId
    kustoClusterName: kusto.outputs.clusterName
    kustoDatabaseName: names.kustoDatabase
    storageAccountName: storage.outputs.storageAccountName
  }
}

output functionAppName string = functionApp.outputs.functionAppName
output kustoClusterUri string = kusto.outputs.clusterUri
output kustoIngestionUri string = kusto.outputs.ingestionUri
