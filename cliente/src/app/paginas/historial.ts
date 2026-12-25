import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { cuenta, dia } from '../nucleo/formato';
import type { Cambio, Pagina } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Buscador } from '../piezas/buscador';
import { Cambios } from '../piezas/cambios';
import { Paginador } from '../piezas/paginador';
import { Problema } from '../piezas/problema';

@Component({
    selector: 'app-historial',
    imports: [Buscador, Cambios, Paginador, Problema],
    template: `
        <div class="cabecera"><h1>Historial</h1></div>
        <p class="entrada">
            Quién agregó, editó o eliminó cada registro. Indica qué campos cambiaron, pero no guarda sus
            valores.
        </p>
        <div class="filtros">
            <app-buscador
                etiqueta="Buscar por usuario, acción o registro"
                [valor]="buscar() ?? ''"
                (buscar)="ir({ buscar: $event || null, pagina: null })"
            />
            <p role="status">{{ total() }}</p>
        </div>
        @if (lista.error()) {
            <app-problema [error]="lista.error()" (reintentar)="lista.reload()" />
        } @else if (datos(); as d) {
            <div [class.actualizando]="lista.isLoading()">
                @for (grupo of dias(); track grupo.dia) {
                    <section class="dia">
                        <h2>{{ grupo.dia }}</h2>
                        <app-cambios [cambios]="grupo.cambios" />
                    </section>
                } @empty {
                    <div class="vacio">
                        <p>
                            {{
                                buscar()
                                    ? 'Ningún cambio coincide con «' + buscar() + '».'
                                    : 'Todavía no hay cambios.'
                            }}
                        </p>
                    </div>
                }
            </div>
            <app-paginador [pagina]="d.pagina" [paginas]="d.paginas" (ir)="ir({ pagina: $event })" />
        } @else {
            <p class="cargando" role="status">Cargando el historial…</p>
        }
    `,
})
export class Historial {
    private readonly router = inject(Router);
    readonly buscar = input<string>();
    readonly pagina = input<string>();

    protected readonly lista = httpResource<Pagina<Cambio>>(() => ({
        url: '/api/Cambio',
        params: { buscar: this.buscar() ?? '', pagina: Math.max(1, Number(this.pagina()) || 1), tamano: 25 },
    }));
    protected readonly datos = conPrevio(this.lista);
    protected readonly total = computed(() => {
        const datos = this.datos();
        return datos ? cuenta(datos.total, 'cambio', 'cambios') : '';
    });
    protected readonly dias = computed(() => {
        const grupos = new Map<string, Cambio[]>();
        for (const cambio of this.datos()?.items ?? []) {
            const clave = dia(cambio.fecha);
            grupos.set(clave, [...(grupos.get(clave) ?? []), cambio]);
        }
        return [...grupos].map(([dia, cambios]) => ({ dia, cambios }));
    });

    protected ir(cambios: { buscar?: string | null; pagina?: number | null }): void {
        void this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
    }
}
