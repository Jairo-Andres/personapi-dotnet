// Los mismos contratos que publica la API (personapi-dotnet/Contracts).

export interface SesionActual {
    usuario: string | null;
    puedeEditar: boolean;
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
}

export interface Telefono {
    num: string;
    oper: string;
    duenio: number;
}

export interface Estudio {
    idProf: number;
    ccPer: number;
    fecha: string | null;
    univer: string | null;
    profesion?: string | null;
}

export interface Profesion {
    id: number;
    nom: string;
    des: string | null;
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
    entidad: 'Persona' | 'Profesion' | 'Estudio' | 'Telefono';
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
