# Política de seguridad

## Versiones con soporte

Solo la última versión de la rama `main`, que es la publicada en la demo.

## Informar de un fallo

No abras un *issue* público. Usa **[Security → Report a vulnerability](https://github.com/Jairo-Andres/personapi-dotnet/security/advisories/new)**: el aviso llega en privado. Incluye los pasos para reproducirlo y qué permitiría hacer.

Es un proyecto personal, sin plazos garantizados ni recompensas. En la demo no hagas pruebas que la dejen sin servicio.

## Lo que ya se sabe

- El usuario `lector` y su contraseña son públicos a propósito: solo consulta datos inventados.
- Las contraseñas de `appsettings.Development.json` solo existen en desarrollo.

Las medidas de protección están en [Arquitectura](docs/ARQUITECTURA.md#acceso) y sus motivos, en [Decisiones técnicas](docs/DECISIONES.md).
