import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import type { Rol } from '../nucleo/modelos';
import { Registro } from '../nucleo/registro';
import { Sesion } from '../nucleo/sesion';
import { Icono } from '../piezas/icono';
import { Inclinar } from '../piezas/inclinar';
import { Roseta } from '../piezas/roseta';

const PERMISOS: Record<Rol, string> = {
    Lector: 'Puedes consultar todos los registros.',
    Editor: 'Puedes consultar, agregar, editar y eliminar registros.',
    Administrador: 'Puedes editar todos los registros y gestionar a los usuarios.',
};

@Component({
    selector: 'app-cuenta',
    imports: [RouterLink, Icono, Inclinar, Roseta],
    template: `
        <h1>Mi cuenta</h1>
        <div class="ficha">
            <div class="ficha-lado">
                <div class="carnet inclinable" appInclinar aria-hidden="true">
                    <app-roseta [semilla]="usuario().toLowerCase()" [lineas]="14" />
                    <span class="carnet-foto">{{ usuario().slice(0, 2).toUpperCase() }}</span>
                    <span class="carnet-datos">
                        <strong>{{ usuario() }}</strong>
                        <span>{{ sesion.rol() }}</span>
                    </span>
                </div>
            </div>
            <div class="ficha-cuerpo">
                <section class="bloque">
                    <h2>{{ sesion.rol() }}</h2>
                    <p>{{ permisos() }}</p>
                    @if (sesion.administra()) {
                        <p>
                            <a class="boton boton-claro" routerLink="/usuarios">
                                <app-icono nombre="usuarios" /> Gestionar usuarios
                            </a>
                        </p>
                    }
                </section>
                <section class="bloque">
                    <h2>Contraseña</h2>
                    @if (sesion.compartida()) {
                        <p>
                            Es una cuenta de demostración que usan varias personas: su contraseña no se
                            cambia.
                        </p>
                    } @else {
                        <p>Al cambiarla se cierran tus sesiones en otros dispositivos.</p>
                        <p>
                            <button type="button" class="boton" (click)="registro.clavePropia()">
                                <app-icono nombre="llave" /> Cambiar contraseña
                            </button>
                        </p>
                    }
                </section>
            </div>
        </div>
    `,
})
export class Cuenta {
    protected readonly sesion = inject(Sesion);
    protected readonly registro = inject(Registro);
    protected readonly usuario = computed(() => this.sesion.usuario() ?? '');
    protected readonly permisos = computed(() => PERMISOS[this.sesion.rol() ?? 'Lector']);
}
