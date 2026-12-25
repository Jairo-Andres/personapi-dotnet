import type { Conteo, GrupoEdad } from '../nucleo/modelos';

/** Un año o una década sin datos se dibuja como cero: saltárselo haría parecer seguidos dos que no lo son. */
function completar<T>(datos: T[], posicion: (dato: T) => number, paso: number, vacio: (n: number) => T): T[] {
    if (datos.length === 0) {
        return [];
    }
    const porPosicion = new Map(datos.map((dato) => [posicion(dato), dato]));
    const posiciones = [...porPosicion.keys()];
    const [desde, hasta] = [Math.min(...posiciones), Math.max(...posiciones)];
    return Array.from({ length: (hasta - desde) / paso + 1 }, (_, i) => {
        const n = desde + i * paso;
        return porPosicion.get(n) ?? vacio(n);
    });
}

/** Como mucho, los últimos veinte años: más columnas no se podrían leer. */
export const aniosSeguidos = (datos: Conteo[]): Conteo[] =>
    completar(
        datos,
        (d) => Number(d.nombre),
        1,
        (n) => ({ nombre: `${n}`, total: 0 }),
    ).slice(-20);

export const decadasSeguidas = (datos: GrupoEdad[]): GrupoEdad[] =>
    completar(
        datos,
        (d) => d.desde,
        10,
        (desde) => ({ desde, mujeres: 0, hombres: 0 }),
    );

/** Marcas del eje: números redondos hasta cubrir el máximo, cinco como mucho. */
export function marcasDelEje(maximo: number): number[] {
    const potencia = 10 ** Math.floor(Math.log10(Math.max(maximo, 1)));
    const paso = [0.1, 0.2, 0.5, 1, 2, 5, 10]
        .map((n) => n * potencia)
        .find((n) => n >= 1 && maximo / n <= 4)!;
    const total = Math.max(1, Math.ceil(maximo / paso));
    return Array.from({ length: total + 1 }, (_, i) => i * paso);
}

/** Los colores van con el operador, no con su puesto: así no cambian cuando cambian los totales. */
const CON_COLOR = ['Claro', 'Movistar', 'Tigo'];

export interface Porcion extends Conteo {
    serie: number;
    porcentaje: number;
}

export function porOperador(datos: Conteo[]): Porcion[] {
    const total = datos.reduce((suma, d) => suma + d.total, 0);
    const otros = datos.filter((d) => !CON_COLOR.includes(d.nombre)).reduce((suma, d) => suma + d.total, 0);
    return [
        ...CON_COLOR.map((nombre) => datos.find((d) => d.nombre === nombre) ?? { nombre, total: 0 }),
        { nombre: 'Otros', total: otros },
    ]
        .map((d, i) => ({ ...d, serie: i + 1, porcentaje: Math.round((d.total / total) * 100) }))
        .filter((d) => d.total > 0);
}
