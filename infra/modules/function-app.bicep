@description('Function App name')
param functionAppName string

@description('App Service Plan name')
param appServicePlanName string

@description('Azure region')
param location string

@description('App Service Plan SKU')
param planSku string

@description('Storage account name for MI-based connection')
param storageAccountName string

@description('Application Insights connection string')
param appInsightsConnectionString string

@description('Kusto cluster URI')
param kustoClusterUri string

@description('Kusto ingestion URI')
param kustoIngestionUri string

@description('Kusto database name')
param kustoDatabaseName string

@description('Log Analytics workspace ID for diagnostics')
param logAnalyticsWorkspaceId string = ''

resource appServicePlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: planSku
    tier: 'ElasticPremium'
  }
  kind: 'elastic'
  properties: {
    maximumElasticWorkerCount: 20
    reserved: false
  }
}

resource functionApp 'Microsoft.Web/sites@2023-12-01' = {
  name: functionAppName
  location: location
  kind: 'functionapp'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    siteConfig: {
      netFrameworkVersion: 'v8.0'
      use32BitWorkerProcess: false
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      appSettings: [
        // MI-based storage connection (no keys)
        { name: 'AzureWebJobsStorage__accountName', value: storageAccountName }
        { name: 'FUNCTIONS_EXTENSION_VERSION', value: '~4' }
        { name: 'FUNCTIONS_WORKER_RUNTIME', value: 'dotnet-isolated' }
        { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsightsConnectionString }
        { name: 'TrueHound__Kusto__ClusterUri', value: kustoClusterUri }
        { name: 'TrueHound__Kusto__IngestionUri', value: kustoIngestionUri }
        { name: 'TrueHound__Kusto__Database', value: kustoDatabaseName }
        { name: 'TrueHound__Kusto__BatchSize', value: '1000' }
        { name: 'TrueHound__Collection__TimerSchedule', value: '0 0 */4 * * *' }
      ]
    }
  }
}

// Diagnostic settings
resource diagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = if (!empty(logAnalyticsWorkspaceId)) {
  name: 'functionapp-diagnostics'
  scope: functionApp
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      { category: 'FunctionAppLogs', enabled: true }
    ]
    metrics: [
      { category: 'AllMetrics', enabled: true }
    ]
  }
}

output functionAppName string = functionApp.name
output principalId string = functionApp.identity.principalId
