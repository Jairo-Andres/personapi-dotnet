import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { cuenta } from '../nucleo/formato';
import type { Pagina, Profesion } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Buscador } from '../piezas/buscador';
import { Icono } from '../piezas/icono';
import { Paginador } from '../piezas/paginador';
import { Problema } from '../piezas/problema';
import { Roseta } from '../piezas/roseta';

@Component({
    selector: 'app-profesiones',
    imports: [Buscador, Icono, Paginador, Problema, Roseta],
    template: `
        <div class="cabecera">
            <h1>Profesiones</h1>
            @if (sesion.puedeEditar()) {
                <button type="button" class="boton" (click)="editar()">
                    <app-icono nombre="mas" /> Agregar profesión
                </button>
            }
        </div>
        <div class="filtros">
            <app-buscador
                etiqueta="Buscar por nombre"
                [valor]="buscar() ?? ''"
                (buscar)="ir({ buscar: $event || null, pagina: null })"
            />
            <p role="status">{{ total() }}</p>
        </div>
        @if (lista.error()) {
            <app-problema [error]="lista.error()" (reintentar)="lista.reload()" />
        } @else if (datos(); as d) {
            @if (d.items.length) {
                <ul class="profesiones" [class.actualizando]="lista.isLoading()">
                    @for (p of d.items; track p.id) {
                        <li>
                            <app-roseta [semilla]="p.nom" [lineas]="7" />
                            <div>
                                <h2>{{ p.nom }}</h2>
                                <p>{{ p.des || 'Sin descripción' }}</p>
                            </div>
                            @if (sesion.puedeEditar()) {
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Editar ' + p.nom"
                                    (click)="editar(p)"
                                >
                                    <app-icono nombre="editar" />
                                </button>
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Eliminar ' + p.nom"
                                    (click)="eliminar(p)"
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
                                ? 'Ninguna coincide con «' + buscar() + '».'
                                : 'Todavía no hay profesiones registradas.'
                        }}
                    </p>
                </div>
            }
            <app-paginador [pagina]="d.pagina" [paginas]="d.paginas" (ir)="ir({ pagina: $event })" />
        } @else {
            <p class="cargando" role="status">Cargando profesiones…</p>
        }
    `,
})
export class Profesiones {
    protected readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    private readonly router = inject(Router);
    readonly buscar = input<string>();
    readonly pagina = input<string>();

    protected readonly lista = httpResource<Pagina<Profesion>>(() => ({
        url: '/api/Profesion',
        params: { buscar: this.buscar() ?? '', pagina: Math.max(1, Number(this.pagina()) || 1), tamano: 20 },
    }));
    protected readonly datos = conPrevio(this.lista);
    protected readonly total = computed(() => {
        const datos = this.datos();
        return datos ? cuenta(datos.total, 'profesión', 'profesiones') : '';
    });

    protected ir(cambios: { buscar?: string | null; pagina?: number | null }): void {
        void this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
    }

    protected async editar(p?: Profesion): Promise<void> {
        if (await this.registro.profesion(p)) {
            this.lista.reload();
        }
    }

    protected async eliminar(p: Profesion): Promise<void> {
        const hecho = await this.registro.eliminar(
            `/api/Profesion/${p.id}`,
            `¿Eliminar ${p.nom}?`,
            'También se eliminarán los estudios de las personas que la tengan. No se puede deshacer.',
        );
        if (hecho) {
            this.lista.reload();
        }
    }
}
