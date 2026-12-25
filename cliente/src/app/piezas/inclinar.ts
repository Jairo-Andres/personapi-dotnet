import { DestroyRef, Directive, ElementRef, inject } from '@angular/core';

/** Inclina el elemento hacia el puntero y mueve su brillo, como al ladear un carné plastificado. */
@Directive({ selector: '[appInclinar]' })
export class Inclinar {
    constructor() {
        const elemento = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
        if (!matchMedia('(hover: hover) and (prefers-reduced-motion: no-preference)').matches) {
            return;
        }

        const mover = (evento: PointerEvent) => {
            const caja = elemento.getBoundingClientRect();
            const x = (evento.clientX - caja.left) / caja.width;
            const y = (evento.clientY - caja.top) / caja.height;
            elemento.style.setProperty('--giro-y', `${(x - 0.5) * 12}deg`);
            elemento.style.setProperty('--giro-x', `${(0.5 - y) * 12}deg`);
            elemento.style.setProperty('--brillo', `${x * 100}%`);
        };
        const soltar = () =>
            ['--giro-x', '--giro-y', '--brillo'].forEach((v) => elemento.style.removeProperty(v));

        elemento.addEventListener('pointermove', mover);
        elemento.addEventListener('pointerleave', soltar);
        inject(DestroyRef).onDestroy(() => {
            elemento.removeEventListener('pointermove', mover);
            elemento.removeEventListener('pointerleave', soltar);
        });
    }
}
