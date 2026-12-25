import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { cuenta } from '../nucleo/formato';
import type { Pagina, Usuario } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Buscador } from '../piezas/buscador';
import { Icono } from '../piezas/icono';
import { Paginador } from '../piezas/paginador';
import { Problema } from '../piezas/problema';
import { Roseta } from '../piezas/roseta';

@Component({
    selector: 'app-usuarios',
    imports: [Buscador, Icono, Paginador, Problema, Roseta],
    template: `
        <div class="cabecera">
            <h1>Usuarios</h1>
            <button type="button" class="boton" (click)="editar()">
                <app-icono nombre="mas" /> Agregar usuario
            </button>
        </div>
        <div class="filtros">
            <app-buscador
                etiqueta="Buscar por usuario"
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
                    @for (u of d.items; track u.nombre) {
                        <li>
                            <app-roseta [semilla]="u.nombre.toLowerCase()" [lineas]="7" />
                            <div>
                                <h2>{{ u.nombre }}</h2>
                                <p>{{ u.rol }}{{ nota(u) }}</p>
                            </div>
                            @if (!u.compartida && !propia(u)) {
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Editar ' + u.nombre"
                                    (click)="editar(u)"
                                >
                                    <app-icono nombre="editar" />
                                </button>
                            }
                            @if (!u.fija && !propia(u)) {
                                <button
                                    type="button"
                                    class="redondo"
                                    [attr.aria-label]="'Eliminar ' + u.nombre"
                                    (click)="eliminar(u)"
                                >
                                    <app-icono nombre="borrar" />
                                </button>
                            }
                        </li>
                    }
                </ul>
            } @else {
                <div class="vacio">
                    <p>Ninguno coincide con «{{ buscar() }}».</p>
                </div>
            }
            <app-paginador [pagina]="d.pagina" [paginas]="d.paginas" (ir)="ir({ pagina: $event })" />
        } @else {
            <p class="cargando" role="status">Cargando usuarios…</p>
        }
    `,
})
export class Usuarios {
    private readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    private readonly router = inject(Router);
    readonly buscar = input<string>();
    readonly pagina = input<string>();

    protected readonly lista = httpResource<Pagina<Usuario>>(() => ({
        url: '/api/Usuario',
        params: { buscar: this.buscar() ?? '', pagina: Math.max(1, Number(this.pagina()) || 1), tamano: 20 },
    }));
    protected readonly datos = conPrevio(this.lista);
    protected readonly total = computed(() => {
        const datos = this.datos();
        return datos ? cuenta(datos.total, 'usuario', 'usuarios') : '';
    });

    protected propia(u: Usuario): boolean {
        return u.nombre === this.sesion.usuario();
    }

    protected nota(u: Usuario): string {
        return this.propia(u) ? ', eres tú' : u.compartida ? ', cuenta de demostración' : '';
    }

    protected ir(cambios: { buscar?: string | null; pagina?: number | null }): void {
        void this.router.navigate([], { queryParams: cambios, queryParamsHandling: 'merge' });
    }

    protected async editar(u?: Usuario): Promise<void> {
        if (await this.registro.usuario(u)) {
            this.lista.reload();
        }
    }

    protected async eliminar(u: Usuario): Promise<void> {
        const hecho = await this.registro.eliminar(
            `/api/Usuario/${encodeURIComponent(u.nombre)}`,
            `¿Eliminar a ${u.nombre}?`,
            'Ya no podrá entrar. Lo que hizo seguirá en el historial.',
        );
        if (hecho) {
            this.lista.reload();
        }
    }
}
