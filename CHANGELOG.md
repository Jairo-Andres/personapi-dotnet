# Cambios

## 2.0.0 (diciembre de 2026)

El laboratorio de 2024, retomado como un proyecto heredado.

**Nuevo**

- Interfaz en Angular 22 con carnés, gráficos, móvil y modo oscuro.
- Inicio de sesión con tres roles, gestión de cuentas y cambio de contraseña.
- Historial de quién cambió cada registro.
- Aviso cuando dos personas editan lo mismo.
- Búsqueda y páginas en todas las listas.
- Demo en Azure con despliegue automático y telemetría sin datos personales.

**Cambia**

- .NET 8 pasa a .NET 10.
- La API exige sesión y sus listas devuelven `items`, `total`, `pagina` y `paginas`.
- Los errores siguen el RFC 9457.

**Corregido**

- Los nueve fallos de la versión de 2024: [detalle y pruebas](docs/PRUEBAS.md#fallos-encontrados-en-la-versión-de-2024).

**Al actualizar:** aplica las migraciones. En desarrollo, borra `personapi-dotnet/personapi.db`.

## 1.0 (octubre de 2024)

Entrega del laboratorio de Arquitectura de Software (etiqueta `TagCompleto`).
