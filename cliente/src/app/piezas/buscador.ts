import { Component, DestroyRef, inject, input, output } from '@angular/core';
import { Icono } from './icono';

@Component({
    selector: 'app-buscador',
    imports: [Icono],
    host: { class: 'buscador', role: 'search' },
    template: `
        <app-icono nombre="buscar" />
        <input
            type="search"
            maxlength="100"
            autocomplete="off"
            [attr.aria-label]="etiqueta()"
            [placeholder]="etiqueta()"
            [value]="valor()"
            (input)="escribir($any($event.target).value)"
        />
    `,
})
export class Buscador {
    readonly etiqueta = input.required<string>();
    readonly valor = input('');
    readonly buscar = output<string>();
    private espera?: ReturnType<typeof setTimeout>;

    constructor() {
        inject(DestroyRef).onDestroy(() => clearTimeout(this.espera));
    }

    /** Espera a que la persona deje de escribir para no pedir una lista por cada letra. */
    protected escribir(texto: string): void {
        clearTimeout(this.espera);
        this.espera = setTimeout(() => this.buscar.emit(texto.trim()), 300);
    }
}
