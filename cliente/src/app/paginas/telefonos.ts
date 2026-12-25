import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { cuenta } from '../nucleo/formato';
import type { Pagina, Telefono } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Buscador } from '../piezas/buscador';
import { Icono } from '../piezas/icono';
import { Paginador } from '../piezas/paginador';
import { Problema } from '../piezas/problema';
import { Roseta } from '../piezas/roseta';

@Component({
    selector: 'app-telefonos',
    imports: [RouterLink, Buscador, Icono, Paginador, Problema, Roseta],
    template: `
        <div class="cabecera"><h1>Teléfonos</h1></div>
        <div class="filtros">
            <app-buscador
                etiqueta="Buscar por número o persona"
                [valor]="buscar() ?? ''"
                (buscar)="ir({ buscar: $event || null, pagina: null })"
            />
            <p role="status">{{ total() }}</p>
        </div>
        @if (lista.error()) {
            <app-problema [error]="lista.error()" (reintentar)="lista.reload()" />
        } @else if (datos(); as d) {
            @if (d.items.length) {
                <ul class="fichas" [class.actualizando]="lista.isLoading()">
                    @for (t of d.items; track t.num) {
                        <li>
                            <app-roseta [semilla]="'' + t.duenio" [lineas]="7" />
                            <div>
                                <h2>{{ t.num }}</h2>
                                <p>
                                    {{ t.oper }}, de
                                    <a [routerLink]="['/personas', t.duenio]">{{ t.persona }}</a>
                                </p>
                            </div>
                            @if (sesion.puedeEditar()) {
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Editar ' + t.num"
                                    (click)="editar(t)"
                                >
                                    <app-icono nombre="editar" />
                                </button>
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Eliminar ' + t.num"
                                    (click)="eliminar(t)"
                                >
                                    <app-icono nombre="borrar" />
                                </button>
                            }
                        </li>
                    }
                </ul>
            } @else {
                <div class="vacio">
                    <p>
                        {{
                            buscar()
                                ? 'Ninguno coincide con «' + buscar() + '».'
                                : 'Todavía no hay teléfonos. Se agregan desde la ficha de cada persona.'
                        }}
                    </p>
                </div>
            }
            <app-paginador [pagina]="d.pagina" [paginas]="d.paginas" (ir)="ir({ pagina: $event })" />
        } @else {
            <p class="cargando" role="status">Cargando teléfonos…</p>
        }
    `,
})
export class Telefonos {
    protected readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    private readonly router = inject(Router);
    readonly buscar = input<string>();
    readonly pagina = input<string>();

    protected readonly lista = httpResource<Pagina<Telefono>>(() => ({
        url: '/api/Telefono',
        params: { buscar: this.buscar() ?? '', pagina: Math.max(1, Number(this.pagina()) || 1), tamano: 20 },
    }));
    protected readonly datos = conPrevio(this.lista);
    protected readonly total = computed(() => {
        const datos = this.datos();
        return datos ? cuenta(datos.total, 'teléfono', 'teléfonos') : '';
    });

    protected ir(cambios: { buscar?: string | null; pagina?: number | null }): void {
        void this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
    }

    protected async editar(t: Telefono): Promise<void> {
        if (await this.registro.telefono(t.duenio, t)) {
            this.lista.reload();
        }
    }

    protected async eliminar(t: Telefono): Promise<void> {
        const hecho = await this.registro.eliminar(
            `/api/Telefono/${encodeURIComponent(t.num)}`,
            '¿Eliminar este teléfono?',
            `${t.persona} dejará de tener el número ${t.num}. No se puede deshacer.`,
        );
        if (hecho) {
            this.lista.reload();
        }
    }
}
