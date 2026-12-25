import { inject } from '@angular/core';
import { type CanActivateFn, Router } from '@angular/router';
import { Sesion } from './sesion';

/** Comodidad para quien navega: el permiso de verdad lo comprueba la API en cada petición. */
export const conSesion: CanActivateFn = (_ruta, estado) =>
    inject(Sesion).usuario() !== null ||
    inject(Router).createUrlTree(
        ['/entrar'],
        estado.url === '/' ? {} : { queryParams: { volver: estado.url } },
    );

export const sinSesion: CanActivateFn = () =>
    inject(Sesion).usuario() === null || inject(Router).createUrlTree(['/']);

export const soloAdministracion: CanActivateFn = () =>
    inject(Sesion).administra() || inject(Router).createUrlTree(['/']);
