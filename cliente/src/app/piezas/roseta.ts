import { Component, computed, effect, input, signal, untracked } from '@angular/core';
import { type Patron, crearPatron, mezclar, trazar } from './patron';

const DURACION = 700;

/** Líneas de seguridad propias de cada semilla. Con la cédula de una persona, son siempre las mismas. */
@Component({
    selector: 'app-roseta',
    host: { 'aria-hidden': 'true' },
    template: `
        <svg viewBox="-104 -104 208 208" fill="none">
            <path class="roseta-fuera" [attr.d]="trazos()[0]" />
            <path class="roseta-dentro" [attr.d]="trazos()[1]" />
        </svg>
    `,
})
export class Roseta {
    readonly semilla = input.required<string>();
    readonly lineas = input(14);

    private readonly visible = signal<Patron | null>(null);
    protected readonly trazos = computed(() => (this.visible() ?? []).map((capa) => trazar(capa)));

    constructor() {
        effect((alCambiar) => {
            const nuevo = crearPatron(this.semilla(), this.lineas());
            const previo = untracked(this.visible);
            if (!previo || matchMedia('(prefers-reduced-motion: reduce)').matches) {
                this.visible.set(nuevo);
                return;
            }

            const inicio = performance.now();
            const paso = (ahora: number) => {
                const t = Math.min(1, Math.max(0, (ahora - inicio) / DURACION));
                this.visible.set(mezclar(previo, nuevo, 1 - (1 - t) ** 3));
                if (t < 1) {
                    cuadro = requestAnimationFrame(paso);
                }
            };
            let cuadro = requestAnimationFrame(paso);
            alCambiar(() => cancelAnimationFrame(cuadro));
        });
    }
}
