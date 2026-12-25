// Los mismos contratos que publica la API (personapi-dotnet/Contracts).

export type Rol = 'Lector' | 'Editor' | 'Administrador';

export interface SesionActual {
    usuario: string | null;
    rol: Rol | null;
    /** De demostración: su contraseña es pública y no se puede cambiar. */
    compartida: boolean;
    pista: string;
}

export interface Pagina<T> {
    items: T[];
    total: number;
    pagina: number;
    tamano: number;
    paginas: number;
}

export type Genero = 'M' | 'F';

export interface Persona {
    cc: number;
    nombre: string;
    apellido: string;
    genero: Genero;
    edad: number | null;
    /** Se devuelve al editar: así el servidor sabe si alguien más cambió el registro. */
    version: number;
}

export interface Telefono {
    num: string;
    oper: string;
    duenio: number;
    persona?: string | null;
    version: number;
}

export interface Estudio {
    idProf: number;
    ccPer: number;
    fecha: string | null;
    univer: string | null;
    profesion?: string | null;
    version: number;
}

export interface Profesion {
    id: number;
    nom: string;
    des: string | null;
    version: number;
}

export interface Usuario {
    nombre: string;
    rol: Rol;
    compartida: boolean;
    /** Está en la configuración del servidor: no se puede eliminar. */
    fija: boolean;
}

export interface Ficha {
    persona: Persona;
    telefonos: Telefono[];
    estudios: Estudio[];
}

export type Accion = 'Creación' | 'Edición' | 'Eliminación';

export interface Cambio {
    id: number;
    fecha: string;
    usuario: string;
    accion: Accion;
    entidad: 'Persona' | 'Profesion' | 'Estudio' | 'Telefono' | 'Usuario';
    clave: string;
    campos: string[];
}

export interface Conteo {
    nombre: string;
    total: number;
}

export interface GrupoEdad {
    desde: number;
    mujeres: number;
    hombres: number;
}

export interface Resumen {
    personas: number;
    profesiones: number;
    estudios: number;
    telefonos: number;
    edades: GrupoEdad[];
    profesionesMasEstudiadas: Conteo[];
    estudiosPorAnio: Conteo[];
    operadores: Conteo[];
}
