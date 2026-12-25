import { Component, input, output } from '@angular/core';
import { Icono } from './icono';

@Component({
    selector: 'app-paginador',
    imports: [Icono],
    template: `
        @if (paginas() > 1) {
            <nav class="paginador" aria-label="Páginas">
                <button
                    type="button"
                    class="boton boton-claro"
                    [disabled]="pagina() <= 1"
                    (click)="ir.emit(pagina() - 1)"
                >
                    <app-icono nombre="volver" /> Anterior
                </button>
                <span>Página {{ pagina() }} de {{ paginas() }}</span>
                <button
                    type="button"
                    class="boton boton-claro"
                    [disabled]="pagina() >= paginas()"
                    (click)="ir.emit(pagina() + 1)"
                >
                    Siguiente <app-icono nombre="siguiente" />
                </button>
            </nav>
        }
    `,
})
export class Paginador {
    readonly pagina = input.required<number>();
    readonly paginas = input.required<number>();
    readonly ir = output<number>();
}
