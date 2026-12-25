import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { mes } from '../nucleo/formato';
import type { Cambio, Estudio, Ficha, Pagina, Persona, Telefono } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Cambios } from '../piezas/cambios';
import { Carnet } from '../piezas/carnet';
import { Icono } from '../piezas/icono';
import { Inclinar } from '../piezas/inclinar';
import { Problema } from '../piezas/problema';

@Component({
    selector: 'app-ficha',
    imports: [RouterLink, Carnet, Icono, Inclinar, Cambios, Problema],
    template: `
        <a class="migaja" routerLink="/personas"><app-icono nombre="volver" /> Personas</a>
        @if (persona(); as p) {
            <div class="ficha">
                <div class="ficha-lado">
                    <app-carnet
                        class="inclinable"
                        appInclinar
                        [persona]="p"
                        [lineas]="14"
                        [style.view-transition-name]="'carnet-' + p.cc"
                    />
                    @if (sesion.puedeEditar()) {
                        <p class="acciones">
                            <button type="button" class="boton" (click)="editar(p)">
                                <app-icono nombre="editar" /> Editar
                            </button>
                            <button type="button" class="boton boton-borrar" (click)="eliminar(p)">
                                <app-icono nombre="borrar" /> Eliminar
                            </button>
                        </p>
                    }
                </div>
                <div class="ficha-cuerpo">
                    <h1>{{ p.nombre }} {{ p.apellido }}</h1>
                    @if (datos(); as d) {
                        <section class="bloque">
                            <div class="cabecera">
                                <h2>Estudios</h2>
                                @if (sesion.puedeEditar()) {
                                    <button type="button" class="boton boton-claro" (click)="estudio()">
                                        <app-icono nombre="mas" /> Agregar estudio
                                    </button>
                                }
                            </div>
                            @if (d.estudios.length) {
                                <ol class="linea">
                                    @for (e of d.estudios; track e.idProf) {
                                        <li>
                                            <p>
                                                <strong>{{ e.profesion }}</strong>
                                                <span>{{ detalle(e) }}</span>
                                            </p>
                                            @if (sesion.puedeEditar()) {
                                                <button
                                                    type="button"
                                                    class="redondo"
                                                    [attr.aria-label]="'Editar ' + e.profesion"
                                                    (click)="estudio(e)"
                                                >
                                                    <app-icono nombre="editar" />
                                                </button>
                                                <button
                                                    type="button"
                                                    class="redondo"
                                                    [attr.aria-label]="'Eliminar ' + e.profesion"
                                                    (click)="quitarEstudio(e)"
                                                >
                                                    <app-icono nombre="borrar" />
                                                </button>
                                            }
                                        </li>
                                    }
                                </ol>
                            } @else {
                                <p class="tenue">Sin estudios registrados.</p>
                            }
                        </section>
                        <section class="bloque">
                            <div class="cabecera">
                                <h2>Teléfonos</h2>
                                @if (sesion.puedeEditar()) {
                                    <button type="button" class="boton boton-claro" (click)="telefono()">
                                        <app-icono nombre="mas" /> Agregar teléfono
                                    </button>
                                }
                            </div>
                            @if (d.telefonos.length) {
                                <ul class="telefonos">
                                    @for (t of d.telefonos; track t.num) {
                                        <li>
                                            <app-icono nombre="telefono" />
                                            <p>
                                                <strong>{{ t.num }}</strong> <span>{{ t.oper }}</span>
                                            </p>
                                            @if (sesion.puedeEditar()) {
                                                <button
                                                    type="button"
                                                    class="redondo"
                                                    [attr.aria-label]="'Editar ' + t.num"
                                                    (click)="telefono(t)"
                                                >
                                                    <app-icono nombre="editar" />
                                                </button>
                                                <button
                                                    type="button"
                                                    class="redondo"
                                                    [attr.aria-label]="'Eliminar ' + t.num"
                                                    (click)="quitarTelefono(t)"
                                                >
                                                    <app-icono nombre="borrar" />
                                                </button>
                                            }
                                        </li>
                                    }
                                </ul>
                            } @else {
                                <p class="tenue">Sin teléfonos registrados.</p>
                            }
                        </section>
                        @if (cambios().length) {
                            <section class="bloque">
                                <h2>Últimos cambios</h2>
                                <app-cambios [cambios]="cambios()" [conDia]="true" [enlazar]="false" />
                            </section>
                        }
                    } @else {
                        <p class="cargando" role="status">Cargando la ficha…</p>
                    }
                </div>
            </div>
        } @else if (!cedula()) {
            <div class="vacio"><p>Esa dirección no corresponde a una cédula.</p></div>
        } @else if (ficha.error()) {
            <app-problema [error]="ficha.error()" (reintentar)="ficha.reload()" />
        } @else {
            <p class="cargando" role="status">Cargando la ficha…</p>
        }
    `,
})
export class FichaPersona {
    protected readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    private readonly router = inject(Router);
    readonly cc = input.required<string>();

    protected readonly cedula = computed(() =>
        /^\d{1,10}$/.test(this.cc()) ? Number(this.cc()) : undefined,
    );
    protected readonly ficha = httpResource<Ficha>(() =>
        this.cedula() ? `/api/Persona/${this.cedula()}/ficha` : undefined,
    );
    private readonly ultima = conPrevio(this.ficha);
    protected readonly datos = computed(() => {
        const datos = this.ultima();
        return !this.ficha.error() && datos?.persona.cc === this.cedula() ? datos : undefined;
    });

    /** La lista ya conoce a la persona: con eso el carné aparece al instante, antes de que responda la API. */
    private readonly conocida = this.router.currentNavigation()?.extras.state?.['persona'] as
        Persona | undefined;
    protected readonly persona = computed(
        () =>
            this.datos()?.persona ??
            (!this.ficha.error() && this.conocida?.cc === this.cedula() ? this.conocida : undefined),
    );

    private readonly historial = httpResource<Pagina<Cambio>>(() =>
        this.cedula() ? `/api/Cambio?tamano=50&buscar=${this.cedula()}` : undefined,
    );
    /** La búsqueda es por «contiene»: aquí se descartan las cédulas que solo se parecen. */
    protected readonly cambios = computed(() =>
        (this.historial.hasValue() ? this.historial.value().items : [])
            .filter((c) => (c.entidad === 'Persona' ? c.clave : c.clave.split('/')[1]) === `${this.cedula()}`)
            .slice(0, 5),
    );

    protected detalle(e: Estudio): string {
        return [e.univer, e.fecha && mes(e.fecha)].filter(Boolean).join(', ') || 'Sin universidad ni fecha';
    }

    protected async editar(persona: Persona): Promise<void> {
        this.refrescar(await this.registro.persona(persona));
    }

    protected async estudio(actual?: Estudio): Promise<void> {
        this.refrescar(await this.registro.estudio(this.cedula()!, actual));
    }

    protected async telefono(actual?: Telefono): Promise<void> {
        this.refrescar(await this.registro.telefono(this.cedula()!, actual));
    }

    protected async quitarEstudio(e: Estudio): Promise<void> {
        this.refrescar(
            await this.registro.eliminar(
                `/api/Estudio/${e.idProf}/${this.cedula()}`,
                '¿Eliminar este estudio?',
                `Se quitará ${e.profesion} de esta persona. No se puede deshacer.`,
            ),
        );
    }

    protected async quitarTelefono(t: Telefono): Promise<void> {
        this.refrescar(
            await this.registro.eliminar(
                `/api/Telefono/${encodeURIComponent(t.num)}`,
                '¿Eliminar este teléfono?',
                `Se quitará el número ${t.num}. No se puede deshacer.`,
            ),
        );
    }

    protected async eliminar(p: Persona): Promise<void> {
        const hecho = await this.registro.eliminar(
            `/api/Persona/${p.cc}`,
            '¿Eliminar a esta persona?',
            `${p.nombre} ${p.apellido} dejará de estar en el registro. No se puede deshacer.`,
        );
        if (hecho) {
            await this.router.navigateByUrl('/personas');
        }
    }

    private refrescar(hecho: boolean): void {
        if (hecho) {
            this.ficha.reload();
            this.historial.reload();
        }
    }
}
