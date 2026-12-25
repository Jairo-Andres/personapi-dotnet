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

## 10. ASP.NET Core Identity para los usuarios

Guardar contraseñas, bloquear cuentas y comparar sin fugas de tiempo son cosas fáciles de hacer mal. Identity ya las resuelve y se integra con EF Core.

**Coste:** añade siete tablas, más de las que se usan hoy.

## 11. Cookie para el navegador, token para los demás

La interfaz Angular no guarda ningún token: en `localStorage` lo podría leer cualquier script que se colara en la página. Usa una cookie `HttpOnly`, que JavaScript no puede leer.

El navegador envía esa cookie solo, y otra web podría aprovecharlo. Por eso, con cookie, la API exige en toda escritura una cabecera `X-XSRF-TOKEN` ligada al usuario; Angular la pone sin configurar nada. Si llega un token JWT, manda el token y no hace falta.

**Coste:** hay dos mecanismos que mantener, aunque comparten usuarios y roles. La interfaz debe servirse desde el mismo dominio que la API.

## 12. Cerrado por defecto

Una ruta nueva exige sesión aunque nadie lo indique. Para escribir hace falta el rol Editor o Administrador, y una prueba recorre todas las rutas y falla si alguna no lo pide.

**Coste:** lo público hay que marcarlo a mano con `[AllowAnonymous]`.

## 13. Tokens de una hora, sin renovación

Una hora limita el daño si un token se filtra y evita guardar tokens de renovación, que habría que proteger y revocar.

Cada token lleva un resumen del sello de seguridad de la cuenta, que cambia con la contraseña y con el rol. La API lo compara en cada petición: un token anterior deja de valer enseguida, sin esperar a que caduque.

**Coste:** una consulta más por petición con token, y el cliente vuelve a iniciar sesión cada hora.

## 14. Páginas numeradas

La lista devuelve `items`, `total`, `pagina` y `paginas`. Es fácil de usar y suficiente para miles de filas.

**Coste:** con millones de filas, las páginas lejanas serían lentas y convendría paginar por la última clave vista. La búsqueda por «contiene» tampoco usa índices.

## 15. El historial se escribe en un solo sitio

Un interceptor de EF Core anota cada creación, edición y eliminación en la misma transacción que la guarda. Así una operación nueva queda registrada sin que nadie tenga que acordarse, y no puede haber un cambio sin su anotación.

Guarda qué campos cambiaron, pero no sus valores. Copiarlos conservaría datos personales de alguien que pidió que lo borraran.

**Coste:** no permite deshacer un cambio. Lo que se modifique directamente en la base de datos no queda anotado. La clave sí se guarda, y en una persona es su cédula.

## 16. Estilos propios, sin marco de CSS

Las páginas Razor cargaban Bootstrap y jQuery, unos 8 MB en el repositorio, para un menú desplegable y unos botones. Ahora hay una hoja de estilos y una tipografía servida desde el propio sitio. Las listas pasan de tabla a tarjetas en el móvil y los colores siguen el modo claro u oscuro del sistema.

**Coste:** la validación completa la hace el servidor; el navegador solo comprueba lo básico, como los campos obligatorios. Un componente complejo habría que escribirlo.

## 17. Telemetría sin datos personales

OpenTelemetry envía trazas, métricas y registros a Application Insights cuando existe `APPLICATIONINSIGHTS_CONNECTION_STRING`. Sin ella no se activa nada.

La dirección de una persona lleva su cédula. Por eso se envía la plantilla de la ruta, `/api/Persona/{id}`, y nunca la dirección real ni los parámetros. Una prueba lo comprueba sobre lo que saldría del proceso.

**Coste:** en las trazas se ve qué operación falló, pero no sobre qué registro. Si la base de datos rechaza una clave repetida por dos peticiones simultáneas, su mensaje de error puede incluir esa clave.

## 18. Angular servido por la misma aplicación

Al compilar, la interfaz queda en `wwwroot/app` y la sirve ASP.NET Core. Es un solo despliegue, no hace falta CORS y la cookie de sesión funciona sin excepciones.

Se eligió Angular porque trae formularios, rutas y protección CSRF, y es una pareja habitual de .NET. Los gráficos son HTML y CSS: una biblioteca pesaría más que toda la interfaz para cuatro dibujos sencillos.

**Coste:** compilar el proyecto completo exige también Node.

## 19. Las páginas Razor se quedan

Funcionan sin JavaScript y usan los mismos servicios, así que las reglas no se duplican. También permiten buscar un estudio entre todos.

**Coste:** son dos interfaces que mantener. Si nadie las usara, serían lo primero que quitar.

## 20. Los estilos de Angular van en archivos globales

Lo habitual es que cada componente lleve los suyos, pero Angular los inserta en la página al vuelo y la CSP solo admite estilos de archivos propios. Permitirlos obligaría a aflojarla o a generar un valor distinto en cada respuesta.

**Coste:** los nombres de clase son comunes a toda la interfaz y hay que evitar que choquen.

## 21. Si dos personas editan lo mismo, la segunda se entera

Antes ganaba la última en guardar y la otra perdía sus cambios sin saberlo. Ahora cada registro tiene un número de versión que sube al editarlo. Quien edita devuelve la que leyó: si ya no es la actual, recibe un 409 y ve los datos nuevos. Si las dos guardan en el mismo instante, lo detecta la base de datos.

Es un número y no el `rowversion` de SQL Server porque también debe funcionar en SQLite. Va en el cuerpo y no en una cabecera `ETag`, porque la ficha devuelve varios registros en una respuesta.

**Coste:** quien no envíe la versión sigue guardando sin comprobar. Se dejó así para no romper a los clientes que ya usan la API.

## 22. Una cuenta con contraseña pública no se bloquea

Bloquear la cuenta tras cinco fallos protege una contraseña secreta. La de la demo es pública: ahí el bloqueo solo servía para que cualquiera dejara a los demás sin entrar. Se marca como compartida en la configuración; no se bloquea y nadie puede cambiarle la contraseña ni el rol.

**Coste:** solo queda el límite de intentos por dirección IP.

## 23. Se comprimen los archivos, pero no las páginas

La interfaz viaja en menos de un tercio de su tamaño. Las páginas y la API quedan sin comprimir: si una respuesta HTTPS mezcla un secreto con texto del visitante, su tamaño comprimido permite adivinar el secreto (ataque BREACH), y las páginas llevan el token CSRF.

**Coste:** las listas de la API ocupan algo más.
