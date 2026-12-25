import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { Sesion } from './sesion';

/** Si la sesión caduca a mitad de uso, lleva a la entrada y después devuelve a la misma página. */
export const alCaducarLaSesion: HttpInterceptorFn = (peticion, siguiente) => {
    const sesion = inject(Sesion);
    const router = inject(Router);
    return siguiente(peticion).pipe(
        catchError((error: unknown) => {
            if (error instanceof HttpErrorResponse && error.status === 401 && sesion.usuario() !== null) {
                const volver = router.url;
                sesion.olvidar();
                void router.navigate(['/entrar'], { queryParams: { volver } });
            }
            return throwError(() => error);
        }),
    );
};
