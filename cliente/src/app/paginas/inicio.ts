import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Barras, Columnas, Operadores, Piramide } from '../graficos/graficos';
import { numero } from '../nucleo/formato';
import type { Cambio, Pagina, Persona, Resumen } from '../nucleo/modelos';
import { conPrevio } from '../nucleo/previo';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Cambios } from '../piezas/cambios';
import { Carnet } from '../piezas/carnet';
import { Icono } from '../piezas/icono';
import { Problema } from '../piezas/problema';
import { Roseta } from '../piezas/roseta';

@Component({
    selector: 'app-inicio',
    imports: [RouterLink, Roseta, Carnet, Icono, Piramide, Barras, Columnas, Operadores, Cambios, Problema],
    template: `
        @if (datos(); as r) {
            <section class="portada" aria-labelledby="total">
                <app-roseta class="portada-roseta" semilla="personapi" [lineas]="22" />
                <div class="portada-cifras">
                    <h1 id="total">
                        <strong>{{ numero(r.personas) }}</strong>
                        {{ r.personas === 1 ? 'persona registrada' : 'personas registradas' }}
                    </h1>
                    <dl>
                        <div>
                            <dt>Estudios</dt>
                            <dd>{{ numero(r.estudios) }}</dd>
                        </div>
                        <div>
                            <dt>Teléfonos</dt>
                            <dd>{{ numero(r.telefonos) }}</dd>
                        </div>
                        <div>
                            <dt>Profesiones</dt>
                            <dd>{{ numero(r.profesiones) }}</dd>
                        </div>
                    </dl>
                    <p class="acciones">
                        <a class="boton boton-tinta" routerLink="/personas">Ver personas</a>
                        @if (sesion.puedeEditar()) {
                            <button type="button" class="boton boton-borde" (click)="agregar()">
                                <app-icono nombre="mas" /> Agregar persona
                            </button>
                        }
                    </p>
                </div>
                <div class="abanico">
                    @for (p of muestra(); track p.cc) {
                        <a [routerLink]="['/personas', p.cc]" [state]="{ persona: p }"
                            ><app-carnet [persona]="p"
                        /></a>
                    }
                </div>
            </section>
            <div class="tablero">
                <div>
                    <app-piramide [datos]="r.edades" />
                    <app-columnas [datos]="r.estudiosPorAnio" />
                </div>
                <div>
                    <app-barras [datos]="r.profesionesMasEstudiadas" />
                    <app-operadores [datos]="r.operadores" />
                </div>
            </div>
            <section class="bloque">
                <div class="cabecera">
                    <h2>Últimos cambios</h2>
                    <a routerLink="/historial">Ver el historial</a>
                </div>
                @if (cambios.hasValue() && cambios.value().items.length) {
                    <app-cambios [cambios]="cambios.value().items" [conDia]="true" />
                } @else if (cambios.hasValue()) {
                    <p class="tenue">Aquí aparecerá cada registro que se agregue, edite o elimine.</p>
                }
            </section>
        } @else if (resumen.error()) {
            <app-problema [error]="resumen.error()" (reintentar)="resumen.reload()" />
        } @else {
            <p class="cargando" role="status">Cargando el resumen…</p>
        }
    `,
})
export class Inicio {
    protected readonly sesion = inject(Sesion);
    private readonly registro = inject(Registro);
    protected readonly resumen = httpResource<Resumen>(() => '/api/Resumen');
    protected readonly datos = conPrevio(this.resumen);
    private readonly personas = httpResource<Pagina<Persona>>(() => '/api/Persona?tamano=3');
    protected readonly muestra = computed(() =>
        this.personas.hasValue() ? this.personas.value().items : [],
    );
    protected readonly cambios = httpResource<Pagina<Cambio>>(() => '/api/Cambio?tamano=5');
    protected readonly numero = numero;

    protected async agregar(): Promise<void> {
        if (await this.registro.persona()) {
            [this.resumen, this.personas, this.cambios].forEach((recurso) => recurso.reload());
        }
    }
}
