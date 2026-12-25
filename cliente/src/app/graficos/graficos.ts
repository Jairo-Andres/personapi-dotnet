import { Component, computed, input } from '@angular/core';
import { cuenta } from '../nucleo/formato';
import type { Conteo, GrupoEdad } from '../nucleo/modelos';
import { Grafico } from './grafico';
import { ConNota } from './nota';
import { aniosSeguidos, decadasSeguidas, marcasDelEje, porOperador } from './series';

const personas = (n: number) => cuenta(n, 'persona', 'personas');
const estudios = (n: number) => cuenta(n, 'estudio', 'estudios');
const telefonos = (n: number) => cuenta(n, 'teléfono', 'teléfonos');

@Component({
    selector: 'app-piramide',
    imports: [Grafico, ConNota],
    template: `
        <app-grafico titulo="Edades" [columnas]="['Edad', 'Mujeres', 'Hombres']" [filas]="tabla()">
            <ul class="leyenda" aria-hidden="true">
                <li class="serie-1">Mujeres</li>
                <li class="serie-2">Hombres</li>
            </ul>
            <div class="piramide" role="group" aria-label="Personas por edad y género">
                @for (g of grupos(); track g.desde) {
                    <div
                        class="piramide-lado izquierda"
                        [appNota]="{ valor: personas(g.mujeres), texto: 'Mujeres, ' + rango(g) }"
                    >
                        <span>{{ g.mujeres || '' }}</span>
                        <i class="barra serie-1" [style.width.%]="ancho(g.mujeres)"></i>
                    </div>
                    <b>{{ rango(g) }}</b>
                    <div
                        class="piramide-lado"
                        [appNota]="{ valor: personas(g.hombres), texto: 'Hombres, ' + rango(g) }"
                    >
                        <i class="barra serie-2" [style.width.%]="ancho(g.hombres)"></i>
                        <span>{{ g.hombres || '' }}</span>
                    </div>
                }
            </div>
        </app-grafico>
    `,
})
export class Piramide {
    readonly datos = input.required<GrupoEdad[]>();
    protected readonly grupos = computed(() => decadasSeguidas(this.datos()).reverse());
    protected readonly tabla = computed(() =>
        this.grupos().map((g) => [this.rango(g), g.mujeres, g.hombres]),
    );
    private readonly maximo = computed(() =>
        Math.max(1, ...this.datos().flatMap((g) => [g.mujeres, g.hombres])),
    );
    protected readonly personas = personas;

    protected rango(g: GrupoEdad): string {
        return `${g.desde} a ${g.desde + 9}`;
    }

    /** Deja sitio para el número al final de la barra. */
    protected ancho(total: number): number {
        return (total / this.maximo()) * 84;
    }
}

@Component({
    selector: 'app-columnas',
    imports: [Grafico, ConNota],
    template: `
        <app-grafico titulo="Estudios por año de grado" [columnas]="['Año', 'Estudios']" [filas]="tabla()">
            <div class="columnas" role="group" aria-label="Estudios por año de grado">
                <div class="columnas-eje" aria-hidden="true">
                    @for (marca of marcas(); track marca) {
                        <span [style.bottom.%]="alto(marca)">{{ marca }}</span>
                    }
                </div>
                @for (d of anios(); track d.nombre) {
                    <div class="columna" [appNota]="{ valor: estudios(d.total), texto: d.nombre }">
                        <i class="barra serie-1" [style.height.%]="alto(d.total)"></i>
                        <small aria-hidden="true">{{ d.nombre }}</small>
                    </div>
                }
            </div>
        </app-grafico>
    `,
})
export class Columnas {
    readonly datos = input.required<Conteo[]>();
    protected readonly anios = computed(() => aniosSeguidos(this.datos()));
    protected readonly tabla = computed(() => this.anios().map((d) => [d.nombre, d.total]));
    protected readonly marcas = computed(() => marcasDelEje(Math.max(...this.anios().map((d) => d.total))));
    protected readonly estudios = estudios;

    protected alto(total: number): number {
        return (total / this.marcas().at(-1)!) * 100;
    }
}

@Component({
    selector: 'app-barras',
    imports: [Grafico, ConNota],
    template: `
        <app-grafico
            titulo="Profesiones más estudiadas"
            [columnas]="['Profesión', 'Estudios']"
            [filas]="tabla()"
        >
            <div class="barras" role="group" aria-label="Profesiones más estudiadas">
                @for (d of datos(); track d.nombre) {
                    <div [appNota]="{ valor: estudios(d.total), texto: d.nombre }">
                        <span>{{ d.nombre }}</span>
                        <i class="barra serie-1" [style.width.%]="(d.total / maximo()) * 88"></i>
                        <b>{{ d.total }}</b>
                    </div>
                }
            </div>
        </app-grafico>
    `,
})
export class Barras {
    readonly datos = input.required<Conteo[]>();
    protected readonly tabla = computed(() => this.datos().map((d) => [d.nombre, d.total]));
    protected readonly maximo = computed(() => Math.max(1, ...this.datos().map((d) => d.total)));
    protected readonly estudios = estudios;
}

@Component({
    selector: 'app-operadores',
    imports: [Grafico, ConNota],
    template: `
        <app-grafico titulo="Teléfonos por operador" [columnas]="['Operador', 'Teléfonos']" [filas]="tabla()">
            <div class="segmentos" role="group" aria-label="Teléfonos por operador">
                @for (p of porciones(); track p.nombre) {
                    <div
                        [class]="'serie-' + p.serie"
                        [style.flex-grow]="p.total"
                        [appNota]="{
                            valor: telefonos(p.total) + ' (' + p.porcentaje + ' %)',
                            texto: p.nombre,
                        }"
                    >
                        @if (p.porcentaje >= 12) {
                            {{ p.porcentaje }} %
                        }
                    </div>
                }
            </div>
            <ul class="leyenda">
                @for (p of porciones(); track p.nombre) {
                    <li [class]="'serie-' + p.serie">{{ p.nombre }}</li>
                }
            </ul>
        </app-grafico>
    `,
})
export class Operadores {
    readonly datos = input.required<Conteo[]>();
    protected readonly porciones = computed(() => porOperador(this.datos()));
    protected readonly tabla = computed(() => this.datos().map((d) => [d.nombre, d.total]));
    protected readonly telefonos = telefonos;
}
