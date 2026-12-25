import { Component, ElementRef, inject, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter, map, pairwise } from 'rxjs';
import { Avisos } from './nucleo/avisos';
import { leerFallo } from './nucleo/errores';
import { Sesion } from './nucleo/sesion';
import { Tema } from './nucleo/tema';
import { Icono, type NombreIcono } from './piezas/icono';
import { Ventana } from './piezas/ventana';

/** Menú, contenido y ventana de edición: lo común a todas las páginas con sesión. */
@Component({
    selector: 'app-marco',
    imports: [RouterOutlet, RouterLink, RouterLinkActive, Icono, Ventana],
    host: { class: 'marco' },
    template: `
        <a class="saltar" href="#contenido" (click)="$event.preventDefault(); contenido.focus()"
            >Ir al contenido</a
        >
        <header class="menu">
            <a class="marca" routerLink="/"
                ><img src="/favicon.svg" alt="" width="36" height="36" /> personapi</a
            >
            <nav aria-label="Principal">
                @for (s of secciones; track s.ruta) {
                    <a
                        [routerLink]="s.ruta"
                        routerLinkActive="activa"
                        ariaCurrentWhenActive="page"
                        [routerLinkActiveOptions]="{ exact: s.ruta === '/' }"
                    >
                        <app-icono [nombre]="s.icono" /> {{ s.texto }}
                    </a>
                }
                @if (sesion.administra()) {
                    <a
                        class="solo-ancho"
                        routerLink="/usuarios"
                        routerLinkActive="activa"
                        ariaCurrentWhenActive="page"
                    >
                        <app-icono nombre="usuarios" /> Usuarios
                    </a>
                }
            </nav>
            <div class="menu-pie">
                <a
                    class="menu-cuenta"
                    routerLink="/cuenta"
                    ariaCurrentWhenActive="page"
                    routerLinkActive="activa"
                >
                    {{ sesion.usuario() }}
                    <small>Mi cuenta</small>
                </a>
                <button
                    type="button"
                    class="redondo"
                    (click)="tema.cambiar()"
                    [attr.aria-label]="tema.oscuro() ? 'Usar modo claro' : 'Usar modo oscuro'"
                >
                    <app-icono [nombre]="tema.oscuro() ? 'sol' : 'luna'" />
                </button>
                <button type="button" class="redondo" aria-label="Salir" (click)="salir()">
                    <app-icono nombre="salir" />
                </button>
            </div>
        </header>
        <main #contenido id="contenido" tabindex="-1"><router-outlet /></main>
        <app-ventana />
    `,
})
export class Marco {
    private readonly router = inject(Router);
    private readonly avisos = inject(Avisos);
    private readonly principal = viewChild.required<ElementRef<HTMLElement>>('contenido');
    protected readonly sesion = inject(Sesion);
    protected readonly tema = inject(Tema);
    protected readonly secciones: { ruta: string; texto: string; icono: NombreIcono }[] = [
        { ruta: '/', texto: 'Inicio', icono: 'inicio' },
        { ruta: '/personas', texto: 'Personas', icono: 'personas' },
        { ruta: '/profesiones', texto: 'Profesiones', icono: 'profesiones' },
        { ruta: '/telefonos', texto: 'Teléfonos', icono: 'telefono' },
        { ruta: '/historial', texto: 'Historial', icono: 'historial' },
    ];

    constructor() {
        // Sin esto, tras pulsar un enlace un lector de pantalla no se entera de que cambió la página.
        this.router.events
            .pipe(
                filter((evento) => evento instanceof NavigationEnd),
                map((evento) => evento.urlAfterRedirects.split('?')[0]),
                pairwise(),
                filter(([antes, ahora]) => antes !== ahora),
                takeUntilDestroyed(),
            )
            .subscribe(() => this.principal().nativeElement.focus({ preventScroll: true }));
    }

    protected async salir(): Promise<void> {
        try {
            await this.sesion.salir();
            await this.router.navigateByUrl('/entrar');
        } catch (error) {
            this.avisos.mostrar(leerFallo(error).mensaje, true);
        }
    }
}
