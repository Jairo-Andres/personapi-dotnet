import type { HttpResourceRef } from '@angular/common/http';
import { type Signal, linkedSignal } from '@angular/core';

/** Conserva los últimos datos mientras llegan los nuevos, para que la página no parpadee al filtrar. */
export function conPrevio<T>(recurso: HttpResourceRef<T | undefined>): Signal<T | undefined> {
    return linkedSignal<T | undefined, T | undefined>({
        source: () => (recurso.hasValue() ? recurso.value() : undefined),
        computation: (valor, previo) => valor ?? previo?.value,
    });
}
