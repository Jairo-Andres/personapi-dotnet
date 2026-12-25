import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { type ApplicationConfig, inject, provideAppInitializer } from '@angular/core';
import {
    provideRouter,
    withComponentInputBinding,
    withInMemoryScrolling,
    withViewTransitions,
} from '@angular/router';
import { alCaducarLaSesion } from './nucleo/caducada';
import { Sesion } from './nucleo/sesion';
import { rutas } from './rutas';

export const configuracion: ApplicationConfig = {
    providers: [
        provideRouter(
            rutas,
            withComponentInputBinding(),
            withInMemoryScrolling({ scrollPositionRestoration: 'enabled' }),
            withViewTransitions({ skipInitialTransition: true }),
        ),
        // HttpClient copia la cookie XSRF-TOKEN en la cabecera X-XSRF-TOKEN sin configurar nada más.
        provideHttpClient(withInterceptors([alCaducarLaSesion])),
        provideAppInitializer(() => inject(Sesion).cargar()),
    ],
};
