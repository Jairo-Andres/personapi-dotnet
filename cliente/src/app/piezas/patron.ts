/** Cada capa es un haz de líneas y cada línea, sus distancias al centro a intervalos iguales de ángulo. */
export type Patron = number[][][];

export const PUNTOS = 180;

/** Generador pseudoaleatorio (mulberry32) sembrado con un texto: el mismo texto da siempre la misma serie. */
function azar(semilla: string): () => number {
    let h = 0x811c9dc5;
    for (const letra of semilla) {
        h = Math.imul(h ^ letra.codePointAt(0)!, 0x01000193);
    }
    return () => {
        h = (h + 0x6d2b79f5) | 0;
        let t = Math.imul(h ^ (h >>> 15), 1 | h);
        t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
        return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
}

/**
 * Roseta como las de seguridad de billetes y documentos: un haz de curvas onduladas que se desplazan
 * un poco entre sí. Los lóbulos son enteros para que cada curva se cierre.
 */
export function crearPatron(semilla: string, lineas = 14): Patron {
    const siguiente = azar(semilla);
    const entero = (min: number, max: number) => min + Math.floor(siguiente() * (max - min + 1));

    // Lo que más distingue a un carné de otro: cuántos lóbulos tiene, lo hondos que son y lo ancho del haz.
    return [0.72, 0.38].map((base) => {
        const lobulos = entero(3, 12);
        const rizos = entero(2, 4);
        const onda = 0.1 + siguiente() * 0.22;
        const fina = 0.02 + siguiente() * 0.06;
        const radio = base * (0.92 + siguiente() * 0.16);
        const giro = 0.25 + siguiente() * 0.95;
        const deriva = siguiente() * Math.PI * 2;
        return Array.from({ length: lineas }, (_l, i) => {
            const avance = (i / lineas) * Math.PI * giro;
            return Array.from({ length: PUNTOS }, (_p, j) => {
                const angulo = (j / PUNTOS) * Math.PI * 2;
                const grande = Math.sin(lobulos * angulo + avance * 2 + deriva);
                const fino = Math.sin(lobulos * rizos * angulo - avance * 3);
                return radio * (1 + onda * grande + fina * fino);
            });
        });
    });
}

/** Punto intermedio entre dos patrones, para pasar de uno a otro sin saltos. */
export const mezclar = (a: Patron, b: Patron, avance: number): Patron =>
    b.map((capa, c) => capa.map((linea, l) => linea.map((r, p) => a[c][l][p] + (r - a[c][l][p]) * avance)));

/** Trazo SVG de una capa. Une los puntos medios con curvas para que no se noten los vértices. */
export function trazar(capa: number[][], radio = 100): string {
    return capa
        .map((linea) => {
            const x = (i: number) => linea[i % PUNTOS] * radio * Math.cos((i / PUNTOS) * Math.PI * 2);
            const y = (i: number) => linea[i % PUNTOS] * radio * Math.sin((i / PUNTOS) * Math.PI * 2);
            let trazo = `M${((x(0) + x(1)) / 2).toFixed(1)} ${((y(0) + y(1)) / 2).toFixed(1)}`;
            for (let i = 1; i <= PUNTOS; i++) {
                const medio = [(x(i) + x(i + 1)) / 2, (y(i) + y(i + 1)) / 2];
                trazo += `Q${x(i).toFixed(1)} ${y(i).toFixed(1)} ${medio[0].toFixed(1)} ${medio[1].toFixed(1)}`;
            }
            return trazo + 'Z';
        })
        .join('');
}
