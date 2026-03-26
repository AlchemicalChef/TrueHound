@description('Function App system-assigned managed identity principal ID')
param functionAppPrincipalId string

@description('ADX cluster name')
param kustoClusterName string

@description('ADX database name')
param kustoDatabaseName string

@description('Storage account name')
param storageAccountName string

// Grant the Function App MI the "Database Ingestor" role on the Kusto database
resource kustoCluster 'Microsoft.Kusto/clusters@2023-08-15' existing = {
  name: kustoClusterName
}

resource kustoDatabase 'Microsoft.Kusto/clusters/databases@2023-08-15' existing = {
  parent: kustoCluster
  name: kustoDatabaseName
}

// Database Ingestor principal assignment (least privilege for data ingestion)
resource ingestorAssignment 'Microsoft.Kusto/clusters/databases/principalAssignments@2023-08-15' = {
  parent: kustoDatabase
  name: 'truehound-ingestor'
  properties: {
    principalId: functionAppPrincipalId
    principalType: 'App'
    role: 'Ingestor'
    tenantId: tenant().tenantId
  }
}

// Storage RBAC — grant MI access to storage instead of using account keys
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-05-01' existing = {
  name: storageAccountName
}

// Storage Blob Data Owner — needed for AzureWebJobsStorage MI-based access
resource storageBlobRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(storageAccount.id, functionAppPrincipalId, 'b7e6dc6d-f1e8-4753-8033-0f276bb0955b')
  scope: storageAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'b7e6dc6d-f1e8-4753-8033-0f276bb0955b') // Storage Blob Data Owner
    principalId: functionAppPrincipalId
    principalType: 'ServicePrincipal'
  }
}

// Storage Queue Data Contributor — needed for Durable Functions queue-based storage
resource storageQueueRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(storageAccount.id, functionAppPrincipalId, '974c5e8b-45b9-4653-ba55-5f855dd0fb88')
  scope: storageAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '974c5e8b-45b9-4653-ba55-5f855dd0fb88') // Storage Queue Data Contributor
    principalId: functionAppPrincipalId
    principalType: 'ServicePrincipal'
  }
}

// Storage Table Data Contributor — needed for Durable Functions table storage
resource storageTableRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(storageAccount.id, functionAppPrincipalId, '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3')
  scope: storageAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '0a9a7e1f-b9d0-4cc4-a60d-0319b160aaa3') // Storage Table Data Contributor
    principalId: functionAppPrincipalId
    principalType: 'ServicePrincipal'
  }
}
