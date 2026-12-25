-- Ejecutar una vez sobre persona_db, conectado como administrador de Entra ID.
-- Sustituye $(AppName) por el nombre de la aplicación (sqlcmd -v AppName=personapi-dotnet).

-- La aplicación lee y escribe datos, pero no puede cambiar el esquema.
CREATE USER [$(AppName)] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [$(AppName)];
ALTER ROLE db_datawriter ADD MEMBER [$(AppName)];

-- El despliegue aplica las migraciones.
CREATE USER [$(AppName)-despliegue] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [$(AppName)-despliegue];
ALTER ROLE db_datawriter ADD MEMBER [$(AppName)-despliegue];
ALTER ROLE db_ddladmin ADD MEMBER [$(AppName)-despliegue];
