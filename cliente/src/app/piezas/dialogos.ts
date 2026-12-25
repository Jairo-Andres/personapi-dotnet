import { Injectable, signal } from '@angular/core';
import type { ValidatorFn } from '@angular/forms';
import type { Observable } from 'rxjs';

export interface Opcion {
    valor: string | number;
    texto: string;
}

export interface Campo {
    clave: string;
    etiqueta: string;
    tipo?: 'texto' | 'numero' | 'fecha' | 'largo' | 'opciones' | 'clave';
    opciones?: Opcion[];
    ayuda?: string;
    /** Para que el gestor de contraseñas sepa cuál es cada una. */
    autocompletar?: 'current-password' | 'new-password';
    /** La clave de un registro no se puede cambiar una vez creado. */
    fijo?: boolean;
    valor: string | number | null;
    reglas?: ValidatorFn[];
    /** Mensaje si no cumple las reglas. */
    error?: string;
}

export type Valores = Record<string, string | number | null>;

export interface Formulario {
    tipo: 'formulario';
    titulo: string;
    campos: Campo[];
    accion: string;
    guardar: (valores: Valores) => Observable<unknown>;
}

export interface Confirmacion {
    tipo: 'confirmacion';
    titulo: string;
    texto: string;
    accion: string;
    guardar: () => Observable<unknown>;
}

export type Dialogo = Formulario | Confirmacion;

/** Abre un formulario o una confirmación. La promesa dice si la operación llegó a completarse. */
@Injectable({ providedIn: 'root' })
export class Dialogos {
    private resolver?: (hecho: boolean) => void;
    readonly abierto = signal<Dialogo | null>(null);

    abrir(dialogo: Dialogo): Promise<boolean> {
        this.cerrar(false);
        this.abierto.set(dialogo);
        return new Promise((resolver) => (this.resolver = resolver));
    }

    cerrar(hecho: boolean): void {
        this.abierto.set(null);
        this.resolver?.(hecho);
        this.resolver = undefined;
    }
}
