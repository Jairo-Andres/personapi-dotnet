# Arquitectura

Es un monolito en ASP.NET Core con dos entradas, la API REST y las páginas Razor, sobre los mismos servicios. Para cuatro tablas y un equipo pequeño, un solo despliegue es lo más simple de operar.

## Capas

```mermaid
flowchart TD
    C[Cliente HTTP] --> A[Controllers/Api]
    N[Navegador] --> W[Controllers/Web + Views]
    A --> S[Services]
    W --> S
    S --> D[Data: PersonaDbContext]
    D --> Q[(SQL Server<br/>producción, Docker y CI)]
    D --> L[(SQLite<br/>desarrollo y pruebas)]
```

| Carpeta | Responsabilidad |
|---|---|
| `Contracts/` | Datos que entran y salen, con sus validaciones |
| `Controllers/Api/` | Traduce resultados a códigos HTTP |
| `Controllers/Web/` | Traduce resultados a mensajes en el formulario; exige el token CSRF |
| `Services/` | Reglas: duplicados, referencias y qué se puede borrar |
| `Data/` | Modelo de EF Core, elección de proveedor y datos de ejemplo |
| `Infrastructure/` | Errores no previstos y comprobación de salud |
| `Migrations/` | Esquema de SQL Server |

Los controladores no consultan la base de datos y los servicios no conocen HTTP. Por eso una regla nueva se escribe una vez y vale para la API y para la web.

## Modelo de datos

```mermaid
erDiagram
    persona ||--o{ telefono : "tiene"
    persona ||--o{ estudios : "cursa"
    profesion ||--o{ estudios : "corresponde a"
    persona {
        bigint cc PK
        nvarchar(45) nombre
        nvarchar(45) apellido
        char(1) genero
        int edad "opcional"
    }
    profesion {
        int id PK
        nvarchar(90) nom
        nvarchar(max) des "opcional"
    }
    estudios {
        int id_prof PK, FK
        bigint cc_per PK, FK
        date fecha "opcional"
        nvarchar(50) univer "opcional"
    }
    telefono {
        nvarchar(15) num PK
        nvarchar(45) oper
        bigint duenio FK
    }
```

- **Al borrar una persona** con teléfonos o estudios, la operación se rechaza.
- **Al borrar una profesión**, sus estudios se borran con ella.

## Respuestas de la API

| Situación | Código | Cuerpo |
|---|---|---|
| Creado | 201 | El recurso, con su URL en `Location` |
| Editado o eliminado | 204 | Vacío |
| Datos inválidos, o persona o profesión que no existe | 400 | `ValidationProblemDetails`, con el campo |
| No encontrado | 404 | `ProblemDetails` |
| Clave repetida, o persona con datos asociados | 409 | `ProblemDetails` |
| Error inesperado | 500 | `ProblemDetails` con `traceId`, sin detalles internos |

Los errores siguen el [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457).

## Configuración

| Clave | Producción | Desarrollo |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | Obligatoria; por variable de entorno | `Data Source=personapi.db` |
| `Database:Provider` | `SqlServer` | `Sqlite` |
| `Database:MigrateOnStartup` | `false` | `true` |
| `Database:SeedDemoData` | `false` | `true` |

En variables de entorno, `:` se escribe `__`. Si falta la cadena de conexión o el proveedor no es válido, la aplicación no arranca.
