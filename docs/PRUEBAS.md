# Pruebas

## Estrategia

Las pruebas arrancan la aplicación completa y la usan por HTTP contra una base de datos real y desechable. No hay dobles: los fallos de este proyecto estaban entre las capas (rutas, validación, claves foráneas), justo lo que un doble escondería.

| Archivo | Qué comprueba |
|---|---|
| `PersonaApiTests`, `ProfesionApiTests`, `EstudioApiTests`, `TelefonoApiTests` | Operaciones, validaciones, duplicados, referencias y 404 |
| `WebTests` | Páginas, formularios con y sin token CSRF y mensajes al usuario |
| `AuthTests` | Tokens, roles, bloqueo de cuentas, límite de intentos y que toda escritura exija un rol que lo permita |
| `SesionTests` | La cookie de la interfaz: no se escribe sin token CSRF ni con el de otra persona |
| `ResumenTests`, `ClienteWebTests` | Datos de los gráficos y ficha; rutas, caché y compresión de la interfaz Angular |
| `UsuarioTests` | Cuentas: quién las gestiona, cuáles no se tocan, y que un token o una sesión anteriores dejen de valer |
| `ConcurrenciaTests` | Que la segunda edición simultánea se rechace en los cuatro recursos |
| `HistorialTests` | Quién, qué y cuándo; que no se guarden valores ni operaciones fallidas |
| `TelemetriaTests` | Que ninguna cédula salga hacia Application Insights |
| `ListasTests` | Páginas completas y sin repetidos, y búsqueda con comodines de SQL |
| `InfraestructuraTests` | Migraciones al día, cabeceras de seguridad, actualización de una base de 2024, salud, errores inesperados y configuración inválida |

Son 197 casos y tardan alrededor de un minuto y medio en una tablet. Uno necesita SQL Server y se omite con SQLite.

La interfaz Angular tiene las suyas en `cliente/`:

- **24 unitarias** (Vitest): sesión, errores de la API, series de los gráficos y líneas de los carnés.
- **9 recorridos** (Playwright) con API y base de datos reales, cada uno en cinco navegadores: Chromium, Firefox y Safari (WebKit) de escritorio, y Android y iPhone emulados. Uno crea y elimina a una persona completa, otro edita a la vez que alguien más y otro gestiona cuentas; dos abren todas las pantallas, en modo claro y oscuro, y fallan si hay un error en la consola, algo se desborda o axe encuentra un problema (WCAG 2.1 AA).

## Ejecutarlas

```bash
dotnet test
npm test --prefix cliente
cd cliente && npx playwright test --project escritorio --project móvil    # con la aplicación en marcha
```

Las del servidor usan SQLite. Para SQL Server, define la conexión; cada ejecución crea su propia base y la borra al terminar:

```bash
PRUEBAS_SQLSERVER="Server=localhost;User Id=sa;Password=...;TrustServerCertificate=True" dotnet test
```

También se puede ejecutar el proyecto directamente. Es lo que funciona en Ubuntu dentro de proot (Termux):

```bash
dotnet run --project personapi-dotnet.Tests
```

La CI ejecuta las dos variantes, mide la cobertura, revisa formato y vulnerabilidades, compila y prueba la interfaz, y la recorre en los cinco navegadores sobre `docker compose` con SQL Server.

## Fallos encontrados en la versión de 2024

Los siete primeros se reprodujeron con la aplicación en marcha antes de corregirlos. Los dos últimos se vieron al leer el código.

| # | Fallo | Antes | Ahora | Prueba |
|---|---|---|---|---|
| 1 | Borrar una persona con teléfonos | 500 | 409 | `Eliminar_con_telefonos_devuelve_409_y_no_borra_nada` |
| 2 | Crear un teléfono con un dueño inexistente | 500 | 400 | `Crear_o_editar_con_un_duenio_inexistente_devuelve_400` |
| 3 | Editar un estudio inexistente | 500 | 404 | `EstudioApiTests.Lo_que_no_existe_devuelve_404` |
| 4 | Editar un teléfono inexistente | 500 | 404 | `TelefonoApiTests.Lo_que_no_existe_devuelve_404` |
| 5 | Editar una profesión inexistente | 500 | 404 | `ProfesionApiTests.Lo_que_no_existe_devuelve_404` |
| 6 | Se aceptaba edad -5 y género «Z» | 201 | 400 | `Crear_con_un_dato_invalido_devuelve_400_y_senala_el_campo` |
| 7 | Los formularios no comprobaban el token CSRF | Guardaba | 400 | `Un_formulario_sin_token_se_rechaza` |
| 8 | Tildes rotas en archivos guardados como ISO-8859 | «c�dula» | «cédula» | Codificación UTF-8 fijada en `.editorconfig` |
| 9 | El borrado en cascada de estudios no estaba en la migración | Modelo y base distintos | Migración añadida | `El_modelo_no_tiene_cambios_sin_migrar` |

## ¿Detectan los fallos?

Para comprobarlo se reintrodujeron a propósito cinco defectos en una copia: sin CSRF, sin control al borrar personas, sin validar al dueño, con edades negativas y sin cascada. Fallaron 13 pruebas, al menos una por defecto.

## Qué no cubren

- Dos peticiones simultáneas reales: se simula el orden en que llegarían a la base de datos.
- Rendimiento y carga.
- Aspecto visual: los recorridos comprueban que todo funciona, cabe y es accesible, pero nadie compara las capturas. A la vista solo se revisó en Chromium.
- Safari en un equipo de Apple: se prueba WebKit, su motor, en Linux.
