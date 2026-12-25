import { Injectable, computed, signal } from '@angular/core';

const CLAVE = 'personapi.tema';

/** Sigue el modo del sistema hasta que alguien elige otro. */
@Injectable({ providedIn: 'root' })
export class Tema {
    private readonly elegido = signal(localStorage.getItem(CLAVE));
    private readonly sistema = matchMedia('(prefers-color-scheme: dark)');

    readonly oscuro = computed(
        () => (this.elegido() ?? (this.sistema.matches ? 'dark' : 'light')) === 'dark',
    );

    constructor() {
        this.aplicar(this.elegido());
    }

    cambiar(): void {
        const nuevo = this.oscuro() ? 'light' : 'dark';
        localStorage.setItem(CLAVE, nuevo);
        this.elegido.set(nuevo);
        this.aplicar(nuevo);
    }

    private aplicar(tema: string | null): void {
        document.documentElement.style.colorScheme = tema ?? '';
    }
}
