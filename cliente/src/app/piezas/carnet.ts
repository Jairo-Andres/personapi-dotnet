import { Component, computed, input } from '@angular/core';
import type { Persona } from '../nucleo/modelos';
import { iniciales, numero } from '../nucleo/formato';
import { Roseta } from './roseta';

/** El carné de una persona. Se usa en la lista, en el inicio y, en grande, en su ficha. */
@Component({
    selector: 'app-carnet',
    imports: [Roseta],
    host: { class: 'carnet' },
    template: `
        <app-roseta [semilla]="'' + persona().cc" [lineas]="lineas()" />
        <span class="carnet-foto" aria-hidden="true">{{ siglas() }}</span>
        <span class="carnet-datos">
            <strong>{{ persona().nombre }} {{ persona().apellido }}</strong>
            <span>C.C. {{ numero(persona().cc) }}</span>
            @if (persona().edad !== null) {
                <span>{{ persona().edad }} años</span>
            }
        </span>
    `,
})
export class Carnet {
    readonly persona = input.required<Persona>();
    readonly lineas = input(9);
    protected readonly siglas = computed(() => iniciales(this.persona().nombre, this.persona().apellido));
    protected readonly numero = numero;
}
