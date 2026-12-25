import { HttpErrorResponse } from '@angular/common/http';

export interface Fallo {
    mensaje: string;
    /** Mensaje de cada campo, con la inicial en minúscula como en los formularios. */
    campos: Record<string, string>;
}

/** Un dato que se rechaza antes de enviarlo. */
export class ErrorDeCampo extends Error {
    constructor(
        readonly campo: string,
        mensaje: string,
    ) {
        super(mensaje);
    }
}

/** Convierte un error de la API (RFC 9457) en algo que se pueda enseñar. */
export function leerFallo(error: unknown): Fallo {
    if (error instanceof ErrorDeCampo) {
        return { mensaje: 'Revisa los campos marcados.', campos: { [error.campo]: error.message } };
    }
    if (!(error instanceof HttpErrorResponse)) {
        return { mensaje: 'Algo falló en esta página. Recárgala e inténtalo de nuevo.', campos: {} };
    }
    if (error.status === 0) {
        return {
            mensaje: 'No hay conexión con el servidor. Inténtalo de nuevo en unos segundos.',
            campos: {},
        };
    }

    const problema = (error.error ?? {}) as { title?: string; errors?: Record<string, string[]> };
    if (problema.errors) {
        const campos = Object.fromEntries(
            Object.entries(problema.errors).map(([campo, mensajes]) => [
                campo.charAt(0).toLowerCase() + campo.slice(1),
                mensajes.join(' '),
            ]),
        );
        return { mensaje: 'Revisa los campos marcados.', campos };
    }

    const porEstado: Record<number, string | undefined> = {
        401: problema.title ?? 'Tu sesión caducó. Vuelve a entrar.',
        403: 'Tu usuario no tiene permiso para hacer esto.',
        404: 'Ese registro ya no existe. Es posible que alguien lo haya eliminado.',
        429: 'Demasiados intentos. Espera un minuto y vuelve a probar.',
    };
    const mensaje =
        porEstado[error.status] ??
        (error.status < 500 ? problema.title : undefined) ??
        'El servidor no pudo completar la operación. Inténtalo de nuevo.';
    return { mensaje, campos: {} };
}
