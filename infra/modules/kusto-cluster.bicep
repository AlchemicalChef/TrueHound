@description('ADX cluster name')
param clusterName string

@description('Database name')
param databaseName string

@description('Azure region')
param location string

@description('SKU name')
param skuName string

@description('SKU tier')
param skuTier string

@description('Log Analytics workspace ID for diagnostics')
param logAnalyticsWorkspaceId string = ''

resource cluster 'Microsoft.Kusto/clusters@2023-08-15' = {
  name: clusterName
  location: location
  sku: {
    name: skuName
    tier: skuTier
    capacity: 2
  }
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    enableStreamingIngest: true
    enableAutoStop: true
    enablePurge: false
    enableDiskEncryption: true
    enableDoubleEncryption: true
  }
}

resource database 'Microsoft.Kusto/clusters/databases@2023-08-15' = {
  parent: cluster
  name: databaseName
  location: location
  kind: 'ReadWrite'
  properties: {
    softDeletePeriod: 'P365D'
    hotCachePeriod: 'P31D'
  }
}

// Diagnostic settings — send audit logs to Log Analytics
resource diagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = if (!empty(logAnalyticsWorkspaceId)) {
  name: 'kusto-diagnostics'
  scope: cluster
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      { categoryGroup: 'allLogs', enabled: true }
    ]
    metrics: [
      { category: 'AllMetrics', enabled: true }
    ]
  }
}

output clusterName string = cluster.name
output clusterUri string = cluster.properties.uri
output ingestionUri string = cluster.properties.dataIngestionUri
output clusterId string = cluster.id
