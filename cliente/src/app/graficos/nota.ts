import { DestroyRef, Directive, ElementRef, inject, input } from '@angular/core';

export interface Nota {
    valor: string;
    texto: string;
}

/** Detalle flotante de una marca, con el puntero o con el teclado. El mismo dato está siempre en la tabla. */
@Directive({ selector: '[appNota]', host: { tabindex: '0', role: 'img', '[attr.aria-label]': 'leida()' } })
export class ConNota {
    readonly appNota = input.required<Nota>();
    private readonly marca = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
    private globo?: HTMLElement;

    constructor() {
        const mostrar = () => this.mostrar();
        const ocultar = () => this.ocultar();
        this.marca.addEventListener('pointerenter', mostrar);
        this.marca.addEventListener('focus', mostrar);
        this.marca.addEventListener('pointerleave', ocultar);
        this.marca.addEventListener('blur', ocultar);
        inject(DestroyRef).onDestroy(ocultar);
    }

    protected leida(): string {
        return `${this.appNota().texto}: ${this.appNota().valor}`;
    }

    private mostrar(): void {
        this.ocultar();
        const valor = document.createElement('strong');
        const texto = document.createElement('span');
        valor.textContent = this.appNota().valor;
        texto.textContent = this.appNota().texto;
        this.globo = document.createElement('div');
        this.globo.className = 'nota-flotante';
        this.globo.append(valor, texto);
        document.body.append(this.globo);

        const caja = this.marca.getBoundingClientRect();
        const mitad = this.globo.offsetWidth / 2 + 8;
        const x = Math.min(Math.max(caja.left + caja.width / 2, mitad), innerWidth - mitad);
        this.globo.style.left = `${x}px`;
        this.globo.style.top = `${Math.max(caja.top - this.globo.offsetHeight - 8, 8)}px`;
    }

    private ocultar(): void {
        this.globo?.remove();
        this.globo = undefined;
    }
}
