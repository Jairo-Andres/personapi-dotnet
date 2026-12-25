# personapi-dotnet

[![CI](https://github.com/Jairo-Andres/personapi-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/Jairo-Andres/personapi-dotnet/actions/workflows/ci.yml)

API REST y páginas web en **ASP.NET Core 10** para gestionar personas, profesiones, estudios y teléfonos, con **Entity Framework Core** y **SQL Server**.

Empezó como laboratorio universitario de Arquitectura de Software. Después lo retomé como lo haría con un proyecto heredado: ejecutarlo, documentar sus fallos, corregirlos y dejar una prueba para que no vuelvan.

## Qué cambió

| Antes | Ahora |
|---|---|
| .NET 8, sin soporte desde noviembre de 2026 | .NET 10 LTS |
| Error 500 al borrar o editar datos relacionados | 400, 404 o 409 con una explicación |
| Aceptaba edades negativas y géneros inexistentes | Validación en la API y en los formularios |
| Formularios sin protección CSRF | Token obligatorio en todos |
| Contraseña de la base en el repositorio | Variables de entorno; sin configurar, no arranca |
| Reglas repetidas en ocho controladores | Una capa de servicios compartida |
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

- Páginas web: <http://localhost:5135>
- API en Swagger: <http://localhost:5135/swagger>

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

![Endpoints documentados en Swagger](docs/img/swagger.png)

Todas admiten `GET`, `POST`, `PUT` y `DELETE`. `/health` indica si hay conexión con la base.

```bash
curl -X POST http://localhost:5135/api/Telefono -H 'Content-Type: application/json' \
  -d '{"num":"3001234567","oper":"Claro","duenio":999}'
```

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Duenio": ["No existe una persona con esa cédula."] }
}
```

## Desarrollo

```bash
dotnet test                                                        # pruebas
dotnet format                                                      # formato
dotnet tool restore                                                # instala dotnet-ef
dotnet ef migrations add <Nombre> --project personapi-dotnet       # tras cambiar el modelo
```

## Documentación

- [Arquitectura](docs/ARQUITECTURA.md): capas, modelo de datos, respuestas y configuración.
- [Decisiones técnicas](docs/DECISIONES.md): qué se eligió, por qué y qué se pierde.
- [Pruebas](docs/PRUEBAS.md): estrategia, fallos encontrados y límites.
- [Laboratorio original](docs/laboratorio/): documento y scripts de 2024, hechos con Isabella Blanco Chaparro. Se conservan como referencia; el esquema vigente es el de las migraciones.

## Límites actuales

- **No tiene inicio de sesión.** Cualquiera que llegue a la aplicación puede cambiar los datos: no la publiques con datos reales.
- Las listas no están paginadas.
