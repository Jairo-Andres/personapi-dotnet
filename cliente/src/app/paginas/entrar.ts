import { Component, type ElementRef, computed, inject, input, signal, viewChild } from '@angular/core';
import { Router } from '@angular/router';
import { leerFallo } from '../nucleo/errores';
import { Sesion } from '../nucleo/sesion';
import { Inclinar } from '../piezas/inclinar';
import { Roseta } from '../piezas/roseta';

@Component({
    selector: 'app-entrar',
    imports: [Roseta, Inclinar],
    host: { class: 'entrar' },
    template: `
        <div class="entrar-escena" aria-hidden="true">
            <app-roseta class="entrar-fondo" [semilla]="semilla()" [lineas]="26" />
            <div class="carnet inclinable" appInclinar>
                <app-roseta [semilla]="semilla()" [lineas]="10" />
                <span class="carnet-foto">{{ semilla().slice(0, 2) }}</span>
                <span class="carnet-datos">
                    <strong>{{ usuario() || 'Tu usuario' }}</strong>
                    <span>personapi</span>
                </span>
            </div>
        </div>
        <main class="entrar-lado">
            <h1>Registro de personas</h1>
            <p class="entrada">
                Cada persona, sus teléfonos y sus estudios. Las líneas de cada carné se dibujan a partir de su
                cédula.
            </p>
            <form (submit)="entrar($event)" novalidate>
                @if (mensaje(); as texto) {
                    <p class="fallo-general" role="alert">{{ texto }}</p>
                }
                <div class="campo">
                    <label for="usuario">Usuario</label>
                    <input
                        #campoUsuario
                        id="usuario"
                        autocomplete="username"
                        autocapitalize="none"
                        spellcheck="false"
                        [value]="usuario()"
                        (input)="usuario.set($any($event.target).value.trim())"
                    />
                </div>
                <div class="campo">
                    <label for="clave">Contraseña</label>
                    <input #campoClave id="clave" type="password" autocomplete="current-password" />
                </div>
                <button type="submit" class="boton" [disabled]="enviando()">
                    {{ enviando() ? 'Entrando…' : 'Entrar' }}
                </button>
            </form>
            @if (sesion.pista()) {
                <p class="pista">{{ sesion.pista() }}</p>
            }
            <p class="enlaces">
                <a href="/">Versión sin JavaScript</a>
                <a href="https://github.com/Jairo-Andres/personapi-dotnet">Código en GitHub</a>
            </p>
        </main>
    `,
})
export class Entrar {
    protected readonly sesion = inject(Sesion);
    private readonly router = inject(Router);
    /** Página a la que se quería ir; llega en la dirección. */
    readonly volver = input<string>();

    private readonly campoUsuario = viewChild.required<ElementRef<HTMLInputElement>>('campoUsuario');
    private readonly campoClave = viewChild.required<ElementRef<HTMLInputElement>>('campoClave');
    protected readonly usuario = signal('');
    protected readonly semilla = computed(() => this.usuario().toLowerCase() || 'personapi');
    protected readonly enviando = signal(false);
    private readonly fallo = signal('');
    protected readonly mensaje = computed(
        () =>
            this.fallo() ||
            (this.sesion.sinConexion()
                ? 'No hay conexión con el servidor. Puede estar arrancando: espera un minuto y prueba.'
                : ''),
    );

    protected async entrar(evento: Event): Promise<void> {
        evento.preventDefault();
        if (this.enviando()) {
            return;
        }
        // Se leen del campo: un gestor de contraseñas puede rellenarlos sin avisar.
        const usuario = this.campoUsuario().nativeElement;
        const clave = this.campoClave().nativeElement;
        if (!usuario.value.trim() || !clave.value) {
            this.fallo.set('Escribe tu usuario y tu contraseña.');
            (usuario.value.trim() ? clave : usuario).focus();
            return;
        }

        this.enviando.set(true);
        this.fallo.set('');
        try {
            await this.sesion.entrar(usuario.value.trim(), clave.value);
            const volver = this.volver();
            // Solo rutas de esta aplicación.
            await this.router.navigateByUrl(
                volver?.startsWith('/') && !volver.startsWith('//') ? volver : '/',
            );
        } catch (error) {
            this.fallo.set(leerFallo(error).mensaje);
            clave.select();
        } finally {
            this.enviando.set(false);
        }
    }
}
