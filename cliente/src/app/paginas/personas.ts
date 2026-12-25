import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { cuenta } from '../nucleo/formato';
import type { Pagina, Persona } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Buscador } from '../piezas/buscador';
import { Carnet } from '../piezas/carnet';
import { Icono } from '../piezas/icono';
import { Paginador } from '../piezas/paginador';
import { Problema } from '../piezas/problema';

@Component({
    selector: 'app-personas',
    imports: [RouterLink, Buscador, Carnet, Icono, Paginador, Problema],
    template: `
        <div class="cabecera">
            <h1>Personas</h1>
            @if (sesion.puedeEditar()) {
                <button type="button" class="boton" (click)="agregar()">
                    <app-icono nombre="mas" /> Agregar persona
                </button>
            }
        </div>
        <div class="filtros">
            <app-buscador
                etiqueta="Buscar por nombre o cédula"
                [valor]="buscar() ?? ''"
                (buscar)="ir({ buscar: $event || null, pagina: null })"
            />
            <p role="status">{{ total() }}</p>
        </div>
        @if (lista.error()) {
            <app-problema [error]="lista.error()" (reintentar)="lista.reload()" />
        } @else if (datos(); as d) {
            @if (d.items.length) {
                <ul class="carnets" [class.actualizando]="lista.isLoading()">
                    @for (p of d.items; track p.cc) {
                        <li>
                            <a [routerLink]="['/personas', p.cc]" [state]="{ persona: p }">
                                <app-carnet [persona]="p" [style.view-transition-name]="'carnet-' + p.cc" />
                            </a>
                        </li>
                    }
                </ul>
            } @else {
                <div class="vacio">
                    <p>
                        {{
                            buscar()
                                ? 'Nadie coincide con «' + buscar() + '».'
                                : 'Todavía no hay personas registradas.'
                        }}
                    </p>
                </div>
            }
            <app-paginador [pagina]="d.pagina" [paginas]="d.paginas" (ir)="ir({ pagina: $event })" />
        } @else {
            <p class="cargando" role="status">Cargando personas…</p>
        }
    `,
})
export class Personas {
    protected readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    private readonly router = inject(Router);
    /** La búsqueda y la página van en la dirección: se pueden compartir y funciona el botón Atrás. */
    readonly buscar = input<string>();
    readonly pagina = input<string>();

    protected readonly lista = httpResource<Pagina<Persona>>(() => ({
        url: '/api/Persona',
        params: { buscar: this.buscar() ?? '', pagina: Math.max(1, Number(this.pagina()) || 1), tamano: 12 },
    }));
    protected readonly datos = conPrevio(this.lista);
    protected readonly total = computed(() => {
        const datos = this.datos();
        return datos ? cuenta(datos.total, 'persona', 'personas') : '';
    });

    protected ir(cambios: { buscar?: string | null; pagina?: number | null }): void {
        void this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
    }

    protected async agregar(): Promise<void> {
        if (await this.registro.persona()) {
            this.lista.reload();
        }
    }
}
