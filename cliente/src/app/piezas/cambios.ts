import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { dia, hora, numero } from '../nucleo/formato';
import type { Accion, Cambio } from '../nucleo/modelos';
import { Icono, type NombreIcono } from './icono';

const VERBOS: Record<Accion, string> = { Creación: 'agregó', Edición: 'editó', Eliminación: 'eliminó' };
const ICONOS: Record<Accion, NombreIcono> = { Creación: 'mas', Edición: 'editar', Eliminación: 'borrar' };
const CAMPOS: Record<string, string> = {
    Nombre: 'nombre',
    Apellido: 'apellido',
    Genero: 'género',
    Edad: 'edad',
    Nom: 'nombre',
    Des: 'descripción',
    Fecha: 'fecha',
    Univer: 'universidad',
    Oper: 'operador',
    Duenio: 'dueño',
    Rol: 'rol',
    Contraseña: 'contraseña',
};

export function describir(cambio: Cambio): string {
    switch (cambio.entidad) {
        case 'Persona':
            return `a la persona ${numero(Number(cambio.clave))}`;
        case 'Estudio':
            return `un estudio de ${numero(Number(cambio.clave.split('/')[1]))}`;
        case 'Usuario':
            return `la cuenta ${cambio.clave}`;
        case 'Profesion':
            return `la profesión ${cambio.clave}`;
        default:
            return `el teléfono ${cambio.clave}`;
    }
}

@Component({
    selector: 'app-cambios',
    imports: [RouterLink, Icono],
    template: `
        <ul class="cambios">
            @for (c of cambios(); track c.id) {
                <li>
                    <span class="cambio-icono" [class.cambio-borrado]="c.accion === 'Eliminación'">
                        <app-icono [nombre]="iconos[c.accion]" />
                    </span>
                    <p>
                        <strong>{{ c.usuario }}</strong> {{ verbos[c.accion] }}
                        @if (enlazar() && cedula(c); as cc) {
                            <a [routerLink]="['/personas', cc]">{{ describir(c) }}</a>
                        } @else {
                            {{ describir(c) }}
                        }
                        @if (c.campos.length) {
                            <span class="tenue">({{ campos(c) }})</span>
                        }
                    </p>
                    <time [attr.datetime]="c.fecha"
                        >{{ conDia() ? dia(c.fecha) + ', ' : '' }}{{ hora(c.fecha) }}</time
                    >
                </li>
            }
        </ul>
    `,
})
export class Cambios {
    readonly cambios = input.required<Cambio[]>();
    readonly conDia = input(false);
    readonly enlazar = input(true);
    protected readonly verbos = VERBOS;
    protected readonly iconos = ICONOS;
    protected readonly describir = describir;
    protected readonly dia = dia;
    protected readonly hora = hora;

    /** La persona a la que afecta, si sigue teniendo sentido abrirla. */
    protected cedula(c: Cambio): string | null {
        if (c.entidad === 'Estudio') {
            return c.clave.split('/')[1];
        }
        return c.entidad === 'Persona' && c.accion !== 'Eliminación' ? c.clave : null;
    }

    protected campos(c: Cambio): string {
        return c.campos.map((campo) => CAMPOS[campo] ?? campo).join(', ');
    }
}
