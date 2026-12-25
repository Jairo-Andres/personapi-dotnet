import { PUNTOS, crearPatron, mezclar, trazar } from './patron';

describe('patrón de seguridad', () => {
    it('la misma cédula da siempre las mismas líneas', () => {
        expect(crearPatron('123456')).toEqual(crearPatron('123456'));
    });

    it('cédulas consecutivas dan líneas distintas', () => {
        const trazos = Array.from({ length: 200 }, (_, i) => trazar(crearPatron(`${9000123000 + i}`, 3)[0]));
        expect(new Set(trazos).size).toBe(200);
    });

    it('no se sale de su círculo', () => {
        for (let i = 0; i < 200; i++) {
            const radios = crearPatron(`${i}`, 6).flat(2);
            expect(Math.max(...radios)).toBeLessThan(1.12);
            expect(Math.min(...radios)).toBeGreaterThan(0);
        }
    });

    it('la mezcla empieza en un patrón y termina en el otro', () => {
        const [a, b] = [crearPatron('a', 2), crearPatron('b', 2)];
        expect(mezclar(a, b, 0)).toEqual(a);
        expect(mezclar(a, b, 1)[0][0][5]).toBeCloseTo(b[0][0][5]);
    });

    it('cierra cada línea', () => {
        const trazo = trazar(crearPatron('x', 3)[0]);
        expect(trazo.match(/Z/g)).toHaveLength(3);
        expect(trazo.match(/Q/g)).toHaveLength(3 * PUNTOS);
    });
});
