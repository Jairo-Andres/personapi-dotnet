# personapi-dotnet

[![CI](https://github.com/Jairo-Andres/personapi-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/Jairo-Andres/personapi-dotnet/actions/workflows/ci.yml)
[![Licencia MIT](https://img.shields.io/badge/licencia-MIT-1A7F37)](LICENSE)

Aplicación full stack para gestionar personas, profesiones, estudios y teléfonos: interfaz en **Angular 22**, API REST en **ASP.NET Core 10** y datos en **SQL Server** con **Entity Framework Core**.

Empezó como laboratorio universitario de Arquitectura de Software. Después lo retomé como lo haría con un proyecto heredado: ejecutarlo, documentar sus fallos, corregirlos y dejar una prueba para que no vuelvan.

**[Probar la demo](https://personapi-dotnet.azurewebsites.net/app/)** · [API en Swagger](https://personapi-dotnet.azurewebsites.net/swagger) · usuario `lector`, contraseña `Lector-2026`

Está en Azure con niveles gratuitos y datos inventados. Si lleva un rato sin uso, la primera carga puede tardar uno o dos minutos.

![Inicio de la aplicación: totales, carnés y gráficos](docs/img/angular-inicio.png)

Cada carné lleva unas líneas de seguridad como las de un documento, dibujadas a partir de la cédula: la misma persona tiene siempre las mismas.

| Lista de personas | En el móvil, modo oscuro |
|---|---|
| ![Lista de personas con un carné para cada una](docs/img/angular-personas.png) | ![Ficha de una persona en un teléfono](docs/img/angular-movil.png) |

## Qué cambió

| Antes | Ahora |
|---|---|
| .NET 8, sin soporte desde noviembre de 2026 | .NET 10 LTS |
| Error 500 al borrar o editar datos relacionados | 400, 404 o 409 con una explicación |
| Aceptaba edades negativas y géneros inexistentes | Validación en la API y en los formularios |
| Formularios sin protección CSRF | Token obligatorio en todos |
| Contraseña de la base en el repositorio | Variables de entorno; sin configurar, no arranca |
| Reglas repetidas en ocho controladores | Una capa de servicios compartida |
| Sin inicio de sesión | JWT en la API, cookie en la web, tres roles y gestión de cuentas |
| Listas completas | Paginación y búsqueda |
| Dos ediciones a la vez: la última borraba la otra sin avisar | La segunda se rechaza y ve los datos actuales |
| Sin rastro de quién cambió algo | Historial con usuario, fecha y campos editados |
| Plantilla de Bootstrap con ids en vez de nombres | Interfaz en Angular con diseño propio, móvil y modo oscuro |
| Sin pruebas | Pruebas automáticas con SQLite y SQL Server |

![Una persona con teléfonos no se puede borrar y la página explica por qué](docs/img/borrado-rechazado.png)

El detalle de cada fallo y su prueba está en [docs/PRUEBAS.md](docs/PRUEBAS.md).

## Probarlo

**Con .NET 10**, sin instalar base de datos (usa SQLite y carga datos inventados):

```bash
git clone https://github.com/Jairo-Andres/personapi-dotnet.git
cd personapi-dotnet
dotnet run --project personapi-dotnet
```

- Páginas sin JavaScript: <http://localhost:5135>
- API en Swagger: <http://localhost:5135/swagger>

**La interfaz Angular** se compila aparte, con Node 24 (o 22.22.3 en adelante). Queda en <http://localhost:5135/app/>:

```bash
cd cliente
npm ci
npm run build
```

Para trabajar en ella, deja la API en marcha y usa `npm start`: se recarga sola en <http://localhost:4200/app/>.

Si ya tenías una copia anterior, borra `personapi-dotnet/personapi.db`: en desarrollo la base no se migra, se vuelve a crear.

En desarrollo hay tres usuarios de ejemplo:

| Usuario | Contraseña | Puede |
|---|---|---|
| `lector` | `Lector-2026` | Consultar |
| `editor` | `Editor-2026` | Consultar, crear, editar y eliminar |
| `admin` | `Admin-2026!` | Además, gestionar las cuentas |

**Con Docker y SQL Server** (requiere un equipo x86-64):

```bash
cp .env.example .env    # escribe una contraseña en MSSQL_SA_PASSWORD
docker compose up --build
```

Queda en <http://localhost:8095>.

## API

| Recurso | Rutas |
|---|---|
| Personas | `/api/Persona`, `/api/Persona/{cc}` |
| Profesiones | `/api/Profesion`, `/api/Profesion/{id}` |
| Estudios | `/api/Estudio`, `/api/Estudio/{idProf}/{ccPer}` |
| Teléfonos | `/api/Telefono`, `/api/Telefono/{num}` |
| Ficha completa de una persona | `/api/Persona/{cc}/ficha` |
| Historial (solo consulta) | `/api/Cambio` |
| Totales para los gráficos (solo consulta) | `/api/Resumen` |
| Cuentas (solo administradores) | `/api/Usuario`, `/api/Usuario/{nombre}` |
| Contraseña propia (solo `PUT`) | `/api/Clave` |
| Sesión del navegador | `/api/Sesion` |

![Endpoints documentados en Swagger](docs/img/swagger.png)

Las cuatro primeras y las cuentas admiten `GET`, `POST`, `PUT` y `DELETE`. Al editar un registro, envía la `version` que leíste: si alguien lo cambió después, responde 409 en vez de pisarlo. Las listas aceptan `?buscar=`, `pagina` y `tamano` (hasta 100). `/health` indica si hay conexión con la base.

Primero se pide un token en `/api/Auth/login`. En Swagger se pega en el botón **Authorize**.

```bash
TOKEN=$(curl -s http://localhost:5135/api/Auth/login -H 'Content-Type: application/json' \
  -d '{"usuario":"editor","clave":"Editor-2026"}' | jq -r .token)

curl -X POST http://localhost:5135/api/Telefono \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"num":"3001234567","oper":"Claro","duenio":999}'
```

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Duenio": ["No existe una persona con esa cédula."] }
}
```

## Publicarlo

Fuera de desarrollo no hay usuarios, claves ni datos de ejemplo. Se configura con variables de entorno:

| Variable | Valor |
|---|---|
| `ConnectionStrings__DefaultConnection` | Conexión a SQL Server |
| `Auth__JwtKey` | Al menos 32 bytes aleatorios: `openssl rand -base64 48` |
| `Auth__Users__0__Name`, `__Password`, `__Role` | Primer usuario; el rol es `Administrador`, `Editor` o `Lector` |
| `Auth__Users__0__Shared` | `true` si su contraseña es pública: no se bloquea ni se puede cambiar |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` si hay un proxy delante |

Las migraciones se aplican como un paso del despliegue: ver [Decisiones técnicas](docs/DECISIONES.md#8-migrar-al-arrancar-solo-fuera-de-producción).

## Desarrollo

```bash
dotnet test                                                        # pruebas del servidor
npm test --prefix cliente                                          # pruebas de la interfaz
npm run e2e --prefix cliente                                       # recorrido en un navegador, con la aplicación en marcha
dotnet format                                                      # formato
dotnet tool restore                                                # instala dotnet-ef
dotnet ef migrations add <Nombre> --project personapi-dotnet       # tras cambiar el modelo
```

## Documentación

- [Arquitectura](docs/ARQUITECTURA.md): capas, modelo de datos, respuestas y configuración.
- [Decisiones técnicas](docs/DECISIONES.md): qué se eligió, por qué y qué se pierde.
- [Pruebas](docs/PRUEBAS.md): estrategia, fallos encontrados y límites.
- [Despliegue](docs/DESPLIEGUE.md): demo en Azure con niveles gratuitos, sin contraseñas de base de datos.
- [Cambios por versión](CHANGELOG.md) y [política de seguridad](SECURITY.md).
- [Laboratorio original](docs/laboratorio/): documento y scripts de 2024, hechos con Isabella Blanco Chaparro. Se conservan como referencia; el esquema vigente es el de las migraciones.

## Límites actuales

- No hay registro ni recuperación de contraseña por correo: las cuentas las crea un administrador, que también puede poner una contraseña nueva.
- Las cuentas se gestionan en la interfaz Angular o en la API, no en la versión sin JavaScript.
- Los estudios de todas las personas solo se pueden buscar juntos en la versión sin JavaScript.
- El historial no guarda los valores anteriores, así que no sirve para deshacer un cambio.

## Licencia

Código bajo licencia [MIT](LICENSE). El documento y los scripts de [`docs/laboratorio/`](docs/laboratorio/) se hicieron en pareja y quedan fuera de esa licencia.

---

Hecho por [Jairo Sierra](https://www.linkedin.com/in/jairo-andres31-analyst) · parte de su [portafolio](https://portafolio-jairo-sierra.vercel.app)
