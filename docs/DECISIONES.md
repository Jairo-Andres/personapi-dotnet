# Decisiones técnicas

Cada una indica qué se eligió, por qué y qué se pierde.

## 1. .NET 10 en vez de .NET 8 o .NET 11

.NET 8 dejó de recibir parches de seguridad el 10 de noviembre de 2026. .NET 11 ya existe, pero .NET 10 es la versión de soporte largo (LTS), hasta noviembre de 2028.

**Coste:** no se usan las novedades de .NET 11.

## 2. SQL Server en producción, SQLite en desarrollo y pruebas

SQL Server no tiene versión para ARM y pesa demasiado para arrancarlo en cada cambio. Con SQLite el proyecto funciona al clonarlo, sin instalar nada más.

**Coste:** no son iguales. SQLite no hace cumplir los largos máximos y compara el texto de otra forma. Por eso la CI ejecuta las mismas pruebas con SQL Server real, y ese resultado es el que manda.

## 3. Las migraciones son solo de SQL Server

Mantener dos juegos de migraciones duplicaría el trabajo por una base que se puede borrar y recrear. En SQLite el esquema sale directamente del modelo.

**Coste:** si cambia el modelo hay que borrar `personapi.db`. Una prueba avisa si falta la migración.

## 4. Servicios sobre EF Core, sin repositorios

La primera versión tenía cuatro repositorios que solo repetían métodos de `DbContext`, y las reglas estaban copiadas en ocho controladores. `DbContext` ya es un repositorio y una unidad de trabajo. Ahora las reglas viven en los servicios.

Tampoco hay interfaces con una única implementación. Las pruebas usan la aplicación completa con una base real, así que no hacen falta dobles.

**Coste:** los servicios dependen de EF Core. Cambiar de ORM obligaría a reescribirlos, algo poco probable aquí.

## 5. Un DTO por entidad

Las entidades ya no salen por la API: así un cambio en la base no rompe a los clientes y nadie puede enviar propiedades de navegación. El mismo DTO sirve para leer, escribir y para los formularios, porque los campos coinciden.

**Coste:** el día que leer y escribir necesiten campos distintos, habrá que separarlos.

## 6. Los casos previsibles no son excepciones

Un duplicado o un registro inexistente son resultados normales: el servicio devuelve un `OperationResult`. Las excepciones quedan para lo inesperado y se traducen en un solo sitio.

La comprobación previa no evita que dos peticiones simultáneas creen lo mismo. Eso lo impide la clave primaria, y la API lo devuelve como 409.

## 7. Borrar una persona no borra sus datos

Al borrar una profesión, sus estudios se eliminan en cascada: ya era así en la primera versión y la página lo avisa. Una persona con teléfonos o estudios, en cambio, no se puede borrar. Antes daba un error 500; ahora se explica qué falta por eliminar.

**Coste:** el usuario da un paso más.

## 8. Migrar al arrancar, solo fuera de producción

Es cómodo en local y en Docker. En producción, varias instancias migrarían a la vez y la aplicación necesitaría permisos para cambiar el esquema. Ahí se aplica como un paso del despliegue:

```bash
dotnet ef migrations script --idempotent --project personapi-dotnet -o migracion.sql
```

## 9. HTTPS fuera de la aplicación

En un contenedor, el certificado lo gestiona el proxy o la plataforma. La redirección interna no hacía nada, porque no había puerto HTTPS configurado, y se quitó.

**Coste:** no se debe exponer el contenedor directamente a internet.
