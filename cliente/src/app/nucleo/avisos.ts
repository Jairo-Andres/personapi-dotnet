import { Injectable, signal } from '@angular/core';

export interface Aviso {
    id: number;
    texto: string;
    error: boolean;
}

@Injectable({ providedIn: 'root' })
export class Avisos {
    private ultimo = 0;
    readonly lista = signal<Aviso[]>([]);

    mostrar(texto: string, error = false): void {
        const id = ++this.ultimo;
        this.lista.update((avisos) => [...avisos, { id, texto, error }]);
        setTimeout(() => this.cerrar(id), error ? 9000 : 5000);
    }

    cerrar(id: number): void {
        this.lista.update((avisos) => avisos.filter((aviso) => aviso.id !== id));
    }
}
