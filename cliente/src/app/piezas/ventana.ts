import { Component, ElementRef, afterRenderEffect, computed, inject, signal, viewChild } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { type Fallo, leerFallo } from '../nucleo/errores';
import { type Campo, Dialogos, type Valores } from './dialogos';
import { Icono } from './icono';

/** Muestra lo que pide {@link Dialogos}. Usa <dialog>, que ya resuelve el foco, Escape y el fondo. */
@Component({
    selector: 'app-ventana',
    imports: [ReactiveFormsModule, Icono],
    template: `
        <dialog
            #ventana
            [class.lateral]="esFormulario()"
            aria-labelledby="ventana-titulo"
            (close)="dialogos.cerrar(false)"
        >
            @if (dialogos.abierto(); as d) {
                <form [formGroup]="grupo()" (ngSubmit)="guardar()" novalidate>
                    <header>
                        <h2 id="ventana-titulo">{{ d.titulo }}</h2>
                        <button type="button" class="redondo" aria-label="Cerrar" (click)="ventana.close()">
                            <app-icono nombre="cerrar" />
                        </button>
                    </header>
                    <div class="ventana-cuerpo">
                        @if (fallo(); as f) {
                            <p class="fallo-general" role="alert">{{ f.mensaje }}</p>
                        }
                        @if (d.tipo === 'confirmacion') {
                            <p>{{ d.texto }}</p>
                        } @else {
                            @for (campo of d.campos; track campo.clave) {
                                <div class="campo">
                                    <label [for]="'campo-' + campo.clave">{{ campo.etiqueta }}</label>
                                    @switch (campo.tipo) {
                                        @case ('opciones') {
                                            <select
                                                [id]="'campo-' + campo.clave"
                                                [formControlName]="campo.clave"
                                                [attr.aria-describedby]="descripcion(campo)"
                                                [attr.aria-invalid]="!!error(campo)"
                                            >
                                                <option [ngValue]="null" disabled>Elige una opción</option>
                                                @for (opcion of campo.opciones; track opcion.valor) {
                                                    <option [ngValue]="opcion.valor">
                                                        {{ opcion.texto }}
                                                    </option>
                                                }
                                            </select>
                                        }
                                        @case ('largo') {
                                            <textarea
                                                rows="3"
                                                [id]="'campo-' + campo.clave"
                                                [formControlName]="campo.clave"
                                                [attr.aria-describedby]="descripcion(campo)"
                                                [attr.aria-invalid]="!!error(campo)"
                                            ></textarea>
                                        }
                                        @default {
                                            <input
                                                [attr.autocomplete]="campo.autocompletar ?? 'off'"
                                                [id]="'campo-' + campo.clave"
                                                [formControlName]="campo.clave"
                                                [type]="tipos[campo.tipo ?? 'texto'] ?? 'text'"
                                                [readOnly]="campo.fijo"
                                                [attr.inputmode]="campo.tipo === 'numero' ? 'numeric' : null"
                                                [attr.aria-describedby]="descripcion(campo)"
                                                [attr.aria-invalid]="!!error(campo)"
                                            />
                                        }
                                    }
                                    @if (error(campo); as mensaje) {
                                        <p class="fallo" [id]="'nota-' + campo.clave">{{ mensaje }}</p>
                                    } @else if (campo.ayuda) {
                                        <p class="ayuda" [id]="'nota-' + campo.clave">{{ campo.ayuda }}</p>
                                    }
                                </div>
                            }
                        }
                    </div>
                    <footer>
                        <button type="button" class="boton boton-claro" (click)="ventana.close()">
                            Cancelar
                        </button>
                        <button
                            type="submit"
                            class="boton"
                            [class.boton-peligro]="d.tipo === 'confirmacion'"
                            [disabled]="enviando()"
                        >
                            {{ enviando() ? 'Un momento…' : d.accion }}
                        </button>
                    </footer>
                </form>
            }
        </dialog>
    `,
})
export class Ventana {
    protected readonly dialogos = inject(Dialogos);
    private readonly ventana = viewChild.required<ElementRef<HTMLDialogElement>>('ventana');

    protected readonly esFormulario = computed(() => this.dialogos.abierto()?.tipo === 'formulario');
    protected readonly fallo = signal<Fallo | null>(null);
    protected readonly enviando = signal(false);
    protected readonly tipos: Partial<Record<string, string>> = { fecha: 'date', clave: 'password' };
    private readonly intentado = signal(false);

    protected readonly grupo = computed(() => {
        const dialogo = this.dialogos.abierto();
        const campos = dialogo?.tipo === 'formulario' ? dialogo.campos : [];
        return new FormGroup(
            Object.fromEntries(
                campos.map((c) => [c.clave, new FormControl(c.valor, { validators: c.reglas ?? [] })]),
            ),
        );
    });

    constructor() {
        afterRenderEffect(() => {
            const abierto = this.dialogos.abierto() !== null;
            const elemento = this.ventana().nativeElement;
            if (abierto && !elemento.open) {
                this.fallo.set(null);
                this.intentado.set(false);
                elemento.showModal();
                elemento
                    .querySelector<HTMLElement>('.campo :is(input:not([readonly]), select, textarea)')
                    ?.focus();
            } else if (!abierto && elemento.open) {
                elemento.close();
            }
        });
    }

    protected error(campo: Campo): string | undefined {
        const control = this.grupo().get(campo.clave);
        const avisar = this.intentado() || control?.touched;
        return avisar && control?.invalid
            ? (campo.error ?? 'Revisa este dato.')
            : this.fallo()?.campos[campo.clave];
    }

    protected descripcion(campo: Campo): string | null {
        return this.error(campo) || campo.ayuda ? 'nota-' + campo.clave : null;
    }

    protected async guardar(): Promise<void> {
        const dialogo = this.dialogos.abierto();
        this.intentado.set(true);
        if (!dialogo || this.enviando()) {
            return;
        }
        if (this.grupo().invalid) {
            this.ventana().nativeElement.querySelector<HTMLElement>('.campo .ng-invalid')?.focus();
            return;
        }

        this.enviando.set(true);
        this.fallo.set(null);
        try {
            await firstValueFrom(
                dialogo.tipo === 'formulario'
                    ? dialogo.guardar(this.leer(dialogo.campos))
                    : dialogo.guardar(),
                { defaultValue: null },
            );
            this.dialogos.cerrar(true);
        } catch (error) {
            this.fallo.set(leerFallo(error));
        } finally {
            this.enviando.set(false);
        }
    }

    /** Lo que se deja vacío se envía como null y los números, como número. */
    private leer(campos: Campo[]): Valores {
        const valores = this.grupo().value as Valores;
        return Object.fromEntries(
            campos.map((campo) => {
                const valor = valores[campo.clave];
                // Los espacios de una contraseña forman parte de ella.
                const limpio = typeof valor === 'string' && campo.tipo !== 'clave' ? valor.trim() : valor;
                if (limpio === '' || limpio === null || limpio === undefined) {
                    return [campo.clave, null];
                }
                return [campo.clave, campo.tipo === 'numero' ? Number(limpio) : limpio];
            }),
        );
    }
}
