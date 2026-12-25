import type { Routes } from '@angular/router';
import { conSesion, sinSesion, soloAdministracion } from './nucleo/guardias';
import { Marco } from './marco';

export const rutas: Routes = [
    {
        path: 'entrar',
        title: 'Entrar - personapi',
        canActivate: [sinSesion],
        loadComponent: () => import('./paginas/entrar').then((m) => m.Entrar),
    },
    {
        path: '',
        component: Marco,
        canActivate: [conSesion],
        children: [
            {
                path: '',
                pathMatch: 'full',
                title: 'Inicio - personapi',
                loadComponent: () => import('./paginas/inicio').then((m) => m.Inicio),
            },
            {
                path: 'personas',
                title: 'Personas - personapi',
                loadComponent: () => import('./paginas/personas').then((m) => m.Personas),
            },
            {
                path: 'personas/:cc',
                title: 'Ficha - personapi',
                loadComponent: () => import('./paginas/ficha').then((m) => m.FichaPersona),
            },
            {
                path: 'profesiones',
                title: 'Profesiones - personapi',
                loadComponent: () => import('./paginas/profesiones').then((m) => m.Profesiones),
            },
            {
                path: 'telefonos',
                title: 'Teléfonos - personapi',
                loadComponent: () => import('./paginas/telefonos').then((m) => m.Telefonos),
            },
            {
                path: 'cuenta',
                title: 'Mi cuenta - personapi',
                loadComponent: () => import('./paginas/cuenta').then((m) => m.Cuenta),
            },
            {
                path: 'usuarios',
                title: 'Usuarios - personapi',
                canActivate: [soloAdministracion],
                loadComponent: () => import('./paginas/usuarios').then((m) => m.Usuarios),
            },
            {
                path: 'historial',
                title: 'Historial - personapi',
                loadComponent: () => import('./paginas/historial').then((m) => m.Historial),
            },
            {
                path: '**',
                title: 'Página no encontrada - personapi',
                loadComponent: () => import('./paginas/no-encontrada').then((m) => m.NoEncontrada),
            },
        ],
    },
];
