// Demo pública en niveles gratuitos: App Service F1 y Azure SQL con la oferta gratuita.
// No hay contraseñas de base de datos: la aplicación y el despliegue entran con su identidad de Azure.

@description('Nombre de la aplicación; también es su dirección en azurewebsites.net.')
param appName string

param location string = resourceGroup().location

@description('Repositorio de GitHub que puede desplegar, como propietario/repositorio.')
param githubRepo string

@description('Usuario de Entra ID que administra la base de datos.')
param sqlAdminLogin string
param sqlAdminObjectId string

@secure()
@minLength(32)
param jwtKey string

@secure()
@minLength(10)
param editorPassword string

@secure()
@minLength(10)
param adminPassword string

var databaseName = 'persona_db'

resource sqlServer 'Microsoft.Sql/servers@2023-08-01' = {
  name: '${appName}-${uniqueString(resourceGroup().id)}'
  location: location
  properties: {
    minimalTlsVersion: '1.2'
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: true
      login: sqlAdminLogin
      sid: sqlAdminObjectId
      tenantId: tenant().tenantId
      principalType: 'User'
    }
  }

  resource database 'databases' = {
    name: databaseName
    location: location
    sku: {
      name: 'GP_S_Gen5'
      tier: 'GeneralPurpose'
      family: 'Gen5'
      capacity: 2
    }
    properties: {
      maxSizeBytes: 34359738368
      requestedBackupStorageRedundancy: 'Local'
      useFreeLimit: true
      // Al agotar la cuota mensual se pausa hasta el mes siguiente, en vez de cobrar.
      freeLimitExhaustionBehavior: 'AutoPause'
    }
  }

  // El nivel gratuito no permite red privada. Esta regla admite conexiones desde Azure;
  // para entrar hace falta además una identidad autorizada en la base.
  resource allowAzure 'firewallRules' = {
    name: 'AllowAllWindowsAzureIps'
    properties: {
      startIpAddress: '0.0.0.0'
      endIpAddress: '0.0.0.0'
    }
  }
}

resource logs 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: '${appName}-registros'
  location: location
  properties: {
    sku: { name: 'PerGB2018' }
    retentionInDays: 30
    // Los primeros 5 GB al mes son gratis; este tope diario queda por debajo.
    workspaceCapping: { dailyQuotaGb: json('0.1') }
  }
}

resource insights 'Microsoft.Insights/components@2020-02-02' = {
  name: '${appName}-monitoreo'
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: logs.id
  }
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: '${appName}-plan'
  location: location
  kind: 'linux'
  sku: {
    name: 'F1'
  }
  properties: {
    reserved: true
  }
}

resource app 'Microsoft.Web/sites@2024-04-01' = {
  name: appName
  location: location
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      http20Enabled: true
      // Sin healthCheckPath: consultaría la base cada minuto, no la dejaría pausarse y agotaría la cuota.
      appSettings: [
        {
          name: 'ConnectionStrings__DefaultConnection'
          value: 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${databaseName};Authentication=Active Directory Managed Identity;Encrypt=True;Connect Timeout=60'
        }
        { name: 'ASPNETCORE_FORWARDEDHEADERS_ENABLED', value: 'true' }
        { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: insights.properties.ConnectionString }
        { name: 'Auth__JwtKey', value: jwtKey }
        { name: 'Auth__LoginHint', value: 'Demo con datos inventados, solo para consultar. Usuario: lector. Contraseña: Lector-2026.' }
        { name: 'Auth__Users__0__Name', value: 'editor' }
        { name: 'Auth__Users__0__Password', value: editorPassword }
        { name: 'Auth__Users__0__Role', value: 'Editor' }
        { name: 'Auth__Users__1__Name', value: 'lector' }
        { name: 'Auth__Users__1__Password', value: 'Lector-2026' } // Pública a propósito: solo consulta datos inventados.
        { name: 'Auth__Users__1__Role', value: 'Lector' }
        { name: 'Auth__Users__1__Shared', value: 'true' }
        { name: 'Auth__Users__2__Name', value: 'admin' }
        { name: 'Auth__Users__2__Password', value: adminPassword }
        { name: 'Auth__Users__2__Role', value: 'Administrador' }
        { name: 'Database__SeedDemoData', value: 'true' }
        { name: 'Swagger__Enabled', value: 'true' }
      ]
    }
  }

  // Solo se despliega con identidad de Azure, no con usuario y contraseña.
  resource scmBasicAuth 'basicPublishingCredentialsPolicies' = {
    name: 'scm'
    properties: {
      allow: false
    }
  }

  resource ftpBasicAuth 'basicPublishingCredentialsPolicies' = {
    name: 'ftp'
    properties: {
      allow: false
    }
  }
}

// Identidad que usa GitHub Actions. Confía en los tokens de la rama main de este repositorio: no hay secretos que guardar.
resource deployer 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: '${appName}-despliegue'
  location: location

  resource github 'federatedIdentityCredentials' = {
    name: 'github-main'
    properties: {
      issuer: 'https://token.actions.githubusercontent.com'
      subject: 'repo:${githubRepo}:ref:refs/heads/main'
      audiences: ['api://AzureADTokenExchange']
    }
  }
}

var websiteContributor = subscriptionResourceId(
  'Microsoft.Authorization/roleDefinitions',
  'de139f84-1756-47ae-9be6-808fbbe84772'
)

resource deployerRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(app.id, deployer.id, websiteContributor)
  scope: app
  properties: {
    roleDefinitionId: websiteContributor
    principalId: deployer.properties.principalId
    principalType: 'ServicePrincipal'
  }
}

output url string = 'https://${app.properties.defaultHostName}'
output sqlServerName string = sqlServer.properties.fullyQualifiedDomainName
output deployerName string = deployer.name
output deployerClientId string = deployer.properties.clientId
