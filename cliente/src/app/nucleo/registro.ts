import { HttpClient, type HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Validators } from '@angular/forms';
import { catchError, firstValueFrom, throwError } from 'rxjs';
import { type Campo, Dialogos, type Valores } from '../piezas/dialogos';
import { Avisos } from './avisos';
import { ErrorDeCampo, leerFallo } from './errores';
import type { Estudio, Pagina, Persona, Profesion, Telefono, Usuario } from './modelos';

const cedula = Validators.pattern(/^[1-9]\d{0,9}$/);
const CLAVE_NUEVA = {
    tipo: 'clave',
    autocompletar: 'new-password',
    valor: '',
    ayuda: 'Al menos 10 caracteres, con mayúscula, minúscula, número y símbolo.',
    reglas: [Validators.required, Validators.minLength(10)],
    error: 'Necesita al menos 10 caracteres.',
} satisfies Partial<Campo>;

/**
 * Crear, editar y eliminar. Las reglas repiten las del servidor solo para avisar antes de enviar:
 * si no coinciden, manda el servidor y su mensaje aparece en el campo.
 */
@Injectable({ providedIn: 'root' })
export class Registro {
    private readonly http = inject(HttpClient);
    private readonly dialogos = inject(Dialogos);
    private readonly avisos = inject(Avisos);

    persona(actual?: Persona): Promise<boolean> {
        return this.formulario(
            '/api/Persona',
            actual && `${actual.cc}`,
            'persona',
            'Persona guardada.',
            [
                {
                    clave: 'cc',
                    etiqueta: 'Cédula',
                    tipo: 'numero',
                    fijo: !!actual,
                    ayuda: actual ? 'La cédula no se puede cambiar.' : 'Hasta 10 dígitos, sin puntos.',
                    valor: actual?.cc ?? null,
                    reglas: [Validators.required, cedula],
                    error: 'Escribe la cédula solo con números, hasta 10 dígitos.',
                },
                this.texto('nombre', 'Nombre', actual?.nombre, 45),
                this.texto('apellido', 'Apellido', actual?.apellido, 45),
                {
                    clave: 'genero',
                    etiqueta: 'Género',
                    tipo: 'opciones',
                    opciones: [
                        { valor: 'F', texto: 'Femenino' },
                        { valor: 'M', texto: 'Masculino' },
                    ],
                    valor: actual?.genero ?? null,
                    reglas: [Validators.required],
                    error: 'Elige una opción.',
                },
                {
                    clave: 'edad',
                    etiqueta: 'Edad (opcional)',
                    tipo: 'numero',
                    valor: actual?.edad ?? null,
                    reglas: [Validators.pattern(/^\d+$/), Validators.max(130)],
                    error: 'La edad debe estar entre 0 y 130.',
                },
            ],
            { version: actual?.version ?? null },
        );
    }

    telefono(duenio: number, actual?: Telefono): Promise<boolean> {
        return this.formulario(
            '/api/Telefono',
            actual && encodeURIComponent(actual.num),
            'teléfono',
            'Teléfono guardado.',
            [
                {
                    clave: 'num',
                    etiqueta: 'Número',
                    fijo: !!actual,
                    ayuda: actual
                        ? 'Para cambiar el número, elimínalo y agrega otro.'
                        : 'Entre 7 y 14 dígitos, con «+» opcional.',
                    valor: actual?.num ?? '',
                    reglas: [Validators.required, Validators.pattern(/^\+?\d{7,14}$/)],
                    error: 'Escribe entre 7 y 14 dígitos, sin espacios.',
                },
                this.texto('oper', 'Operador', actual?.oper, 45),
            ],
            { duenio, version: actual?.version ?? null },
        );
    }

    async estudio(ccPer: number, actual?: Estudio): Promise<boolean> {
        let profesiones: Profesion[];
        try {
            profesiones = await this.profesiones();
        } catch (error) {
            this.avisos.mostrar(leerFallo(error).mensaje, true);
            return false;
        }
        if (profesiones.length === 0) {
            this.avisos.mostrar('Primero agrega una profesión en la sección Profesiones.', true);
            return false;
        }

        const elegibles = actual ? profesiones.filter((p) => p.id === actual.idProf) : profesiones;
        return this.formulario(
            '/api/Estudio',
            actual && `${actual.idProf}/${ccPer}`,
            'estudio',
            'Estudio guardado.',
            [
                {
                    clave: 'idProf',
                    etiqueta: 'Profesión',
                    tipo: 'opciones',
                    opciones: elegibles.map((p) => ({ valor: p.id, texto: p.nom })),
                    valor: actual?.idProf ?? null,
                    reglas: [Validators.required],
                    error: 'Elige una profesión.',
                },
                this.texto('univer', 'Universidad (opcional)', actual?.univer, 50, false),
                {
                    clave: 'fecha',
                    etiqueta: 'Fecha de grado (opcional)',
                    tipo: 'fecha',
                    valor: actual?.fecha ?? null,
                },
            ],
            { ccPer, version: actual?.version ?? null },
        );
    }

    profesion(actual?: Profesion): Promise<boolean> {
        return this.formulario(
            '/api/Profesion',
            actual && `${actual.id}`,
            'profesión',
            'Profesión guardada.',
            [
                {
                    clave: 'id',
                    etiqueta: 'Código',
                    tipo: 'numero',
                    fijo: !!actual,
                    ayuda: actual ? 'El código no se puede cambiar.' : 'Un número que no use otra profesión.',
                    valor: actual?.id ?? null,
                    reglas: [Validators.required, Validators.pattern(/^[1-9]\d{0,8}$/)],
                    error: 'Escribe un número positivo.',
                },
                this.texto('nom', 'Nombre', actual?.nom, 90),
                { clave: 'des', etiqueta: 'Descripción (opcional)', tipo: 'largo', valor: actual?.des ?? '' },
            ],
            { version: actual?.version ?? null },
        );
    }

    usuario(actual?: Usuario): Promise<boolean> {
        return this.formulario(
            '/api/Usuario',
            actual && encodeURIComponent(actual.nombre),
            'usuario',
            actual ? 'Usuario actualizado. Tendrá que volver a entrar.' : 'Usuario creado.',
            [
                {
                    clave: 'nombre',
                    etiqueta: 'Usuario',
                    fijo: !!actual,
                    ayuda: actual
                        ? 'El usuario no se puede cambiar.'
                        : 'Letras sin tilde, números y - . _ @ +',
                    valor: actual?.nombre ?? '',
                    reglas: [Validators.required, Validators.pattern(/^[\w.@+-]{1,50}$/)],
                    error: 'Usa letras sin tilde, números y - . _ @ +, sin espacios.',
                },
                {
                    clave: 'rol',
                    etiqueta: 'Rol',
                    tipo: 'opciones',
                    opciones: [
                        { valor: 'Lector', texto: 'Lector: solo consulta' },
                        { valor: 'Editor', texto: 'Editor: también agrega, edita y elimina' },
                        { valor: 'Administrador', texto: 'Administrador: también gestiona usuarios' },
                    ],
                    valor: actual?.rol ?? 'Lector',
                    reglas: [Validators.required],
                },
                {
                    ...CLAVE_NUEVA,
                    clave: 'clave',
                    etiqueta: actual ? 'Contraseña nueva (opcional)' : 'Contraseña',
                    ayuda: actual ? 'Déjala vacía para conservar la actual.' : CLAVE_NUEVA.ayuda,
                    reglas: actual ? [Validators.minLength(10)] : CLAVE_NUEVA.reglas,
                },
            ],
        );
    }

    async clavePropia(): Promise<void> {
        const hecho = await this.dialogos.abrir({
            tipo: 'formulario',
            titulo: 'Cambiar contraseña',
            accion: 'Cambiar',
            campos: [
                {
                    clave: 'actual',
                    etiqueta: 'Contraseña actual',
                    tipo: 'clave',
                    autocompletar: 'current-password',
                    valor: '',
                    reglas: [Validators.required],
                    error: 'Escribe tu contraseña actual.',
                },
                { ...CLAVE_NUEVA, clave: 'nueva', etiqueta: 'Contraseña nueva' },
                {
                    clave: 'repetida',
                    etiqueta: 'Repite la contraseña nueva',
                    tipo: 'clave',
                    autocompletar: 'new-password',
                    valor: '',
                    reglas: [Validators.required],
                    error: 'Repite la contraseña nueva.',
                },
            ],
            guardar: ({ actual, nueva, repetida }) =>
                nueva === repetida
                    ? this.http.put('/api/Clave', { actual, nueva })
                    : throwError(() => new ErrorDeCampo('repetida', 'No coincide con la contraseña nueva.')),
        });
        if (hecho) {
            this.avisos.mostrar('Contraseña cambiada. Tus otras sesiones se cerrarán.');
        }
    }

    async eliminar(ruta: string, titulo: string, texto: string): Promise<boolean> {
        const hecho = await this.dialogos.abrir({
            tipo: 'confirmacion',
            titulo,
            texto,
            accion: 'Eliminar',
            guardar: () => this.http.delete(ruta),
        });
        if (hecho) {
            this.avisos.mostrar('Registro eliminado.');
        }
        return hecho;
    }

    /** La API entrega como mucho cien por página. */
    private async profesiones(): Promise<Profesion[]> {
        const todas: Profesion[] = [];
        let paginas = 1;
        for (let pagina = 1; pagina <= paginas; pagina++) {
            const datos = await firstValueFrom(
                this.http.get<Pagina<Profesion>>('/api/Profesion', { params: { pagina, tamano: 100 } }),
            );
            todas.push(...datos.items);
            paginas = datos.paginas;
        }
        return todas.sort((a, b) => a.nom.localeCompare(b.nom, 'es'));
    }

    /** Devuelve si hay que volver a cargar los datos: porque se guardaron o porque ya no eran los actuales. */
    private async formulario(
        recurso: string,
        clave: string | undefined,
        nombre: string,
        hecho: string,
        campos: Campo[],
        fijos: Valores = {},
    ): Promise<boolean> {
        let desactualizado = false;
        const guardado = await this.dialogos.abrir({
            tipo: 'formulario',
            titulo: `${clave ? 'Editar' : 'Agregar'} ${nombre}`,
            accion: 'Guardar',
            campos,
            guardar: (valores) => {
                const datos = { ...valores, ...fijos };
                return clave
                    ? this.http.put(`${recurso}/${clave}`, datos).pipe(
                          catchError((error: HttpErrorResponse) => {
                              desactualizado ||= error.status === 409 || error.status === 404;
                              return throwError(() => error);
                          }),
                      )
                    : this.http.post(recurso, datos);
            },
        });
        if (guardado) {
            this.avisos.mostrar(hecho);
        }
        return guardado || desactualizado;
    }

    private texto(
        clave: string,
        etiqueta: string,
        valor: string | null | undefined,
        largo: number,
        obligatorio = true,
    ): Campo {
        return {
            clave,
            etiqueta,
            valor: valor ?? '',
            reglas: [
                ...(obligatorio ? [Validators.required, Validators.pattern(/\S/)] : []),
                Validators.maxLength(largo),
            ],
            error: obligatorio
                ? `Es obligatorio y admite hasta ${largo} caracteres.`
                : `Admite hasta ${largo} caracteres.`,
        };
    }
}
