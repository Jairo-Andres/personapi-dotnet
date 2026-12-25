import { Component, computed, input, output } from '@angular/core';
import { leerFallo } from '../nucleo/errores';

/** Aviso de que algo no se pudo cargar, con la opción de volver a intentarlo. */
@Component({
    selector: 'app-problema',
    template: `
        <div class="vacio" role="alert">
            <p>{{ mensaje() }}</p>
            <button type="button" class="boton boton-claro" (click)="reintentar.emit()">Reintentar</button>
        </div>
    `,
})
export class Problema {
    readonly error = input.required<unknown>();
    readonly reintentar = output<void>();
    protected readonly mensaje = computed(() => leerFallo(this.error()).mensaje);
}
