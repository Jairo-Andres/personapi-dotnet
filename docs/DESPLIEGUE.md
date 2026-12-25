# Despliegue en Azure

La demo usa solo niveles gratuitos y se crea con [infra/main.bicep](../infra/main.bicep).

```mermaid
flowchart LR
    G[GitHub Actions<br/>rama main] -- "OIDC, sin secretos" --> I[Identidad de despliegue]
    I -- migraciones --> D[(Azure SQL<br/>oferta gratuita)]
    I -- publicar --> A[App Service F1]
    U[Navegador] -- HTTPS --> A
    A -- "identidad administrada" --> D
    A -- "trazas y errores" --> M[Application Insights]
```

| Recurso | Nivel | Límite |
|---|---|---|
| App Service (Linux) | F1 | 60 minutos de CPU al día; se duerme sin uso |
| Azure SQL Database | Oferta gratuita, sin servidor | 100 000 segundos de vCore al mes |
| Application Insights | Primeros 5 GB al mes gratis | Tope de 0,1 GB al día y una traza por segundo |

**No genera cargos por la base:** al agotar la cuota se pausa hasta el mes siguiente. Tras un rato sin uso, la primera visita puede tardar uno o dos minutos, porque despiertan la aplicación y la base.

La interfaz Angular se compila en el despliegue y viaja dentro de la misma aplicación: no añade recursos ni costo.

El nivel gratuito no permite preparar la versión nueva aparte: durante la publicación, la demo puede dar errores cerca de un minuto.

## Seguridad

- **No hay contraseñas de base de datos.** El servidor SQL solo admite identidades de Entra ID.
- **Permisos mínimos:** la aplicación lee y escribe datos, pero no cambia el esquema. Las migraciones las aplica la identidad de despliegue.
- **GitHub no guarda secretos de Azure.** Azure confía en los tokens de la rama `main` de este repositorio.
- La publicación con usuario y contraseña está desactivada, y todo el tráfico va por HTTPS.

## Crear el entorno

```bash
az group create -n personapi-demo -l westus3
az deployment group create -g personapi-demo -f infra/main.bicep -p \
  appName=personapi-dotnet \
  githubRepo=Jairo-Andres/personapi-dotnet \
  sqlAdminLogin="$(az ad signed-in-user show --query userPrincipalName -o tsv)" \
  sqlAdminObjectId="$(az ad signed-in-user show --query id -o tsv)" \
  jwtKey="$(openssl rand -base64 48)" \
  editorPassword='<elige una>' \
  adminPassword='<elige otra>'
```

Después:

1. Ejecuta [infra/permisos.sql](../infra/permisos.sql) en la base para autorizar a las dos identidades.
2. En GitHub, en *Settings → Secrets and variables → Actions → Variables*, define `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `AZURE_APP_NAME`, `AZURE_APP_URL` y `AZURE_SQL_SERVER`. Son identificadores, no secretos.
3. Lanza el flujo **Desplegar en Azure**. A partir de ahí se ejecuta solo cuando la CI de `main` termina bien.

Volver a desplegar la infraestructura con otra `jwtKey` cierra las sesiones de la API. Cambiar `editorPassword` o `adminPassword` no modifica un usuario que ya existe: su contraseña se cambia en «Mi cuenta».

## Ver qué pasa

En el portal de Azure, abre `personapi-dotnet-monitoreo`: **Failures** muestra los errores y **Performance**, los tiempos por operación. También se puede consultar desde la terminal:

```bash
az monitor log-analytics query -o table \
  -w "$(az monitor log-analytics workspace show -g personapi-demo -n personapi-dotnet-registros --query customerId -o tsv)" \
  --analytics-query 'AppRequests | summarize total=count(), fallos=countif(Success == false), ms=avg(DurationMs) by Name'
```

## Borrarlo todo

```bash
az group delete -n personapi-demo
```
