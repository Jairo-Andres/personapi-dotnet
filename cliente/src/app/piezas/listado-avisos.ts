import { Component, inject } from '@angular/core';
import { Avisos } from '../nucleo/avisos';
import { Icono } from './icono';

@Component({
    selector: 'app-listado-avisos',
    imports: [Icono],
    host: { class: 'avisos', role: 'status', 'aria-live': 'polite' },
    template: `
        @for (aviso of avisos.lista(); track aviso.id) {
            <p class="aviso" [class.aviso-error]="aviso.error" animate.leave="se-va">
                {{ aviso.texto }}
                <button
                    type="button"
                    class="redondo"
                    aria-label="Cerrar aviso"
                    (click)="avisos.cerrar(aviso.id)"
                >
                    <app-icono nombre="cerrar" />
                </button>
            </p>
        }
    `,
})
export class ListadoAvisos {
    protected readonly avisos = inject(Avisos);
}
