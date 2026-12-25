import { aniosSeguidos, decadasSeguidas, marcasDelEje, porOperador } from './series';

describe('series de los gráficos', () => {
    it('rellena con cero los años sin estudios', () => {
        expect(
            aniosSeguidos([
                { nombre: '2020', total: 2 },
                { nombre: '2023', total: 1 },
            ]).map((d) => [d.nombre, d.total]),
        ).toEqual([
            ['2020', 2],
            ['2021', 0],
            ['2022', 0],
            ['2023', 1],
        ]);
    });

    it('muestra como mucho los últimos veinte años', () => {
        const anios = aniosSeguidos([
            { nombre: '1960', total: 1 },
            { nombre: '2024', total: 1 },
        ]);
        expect(anios).toHaveLength(20);
        expect(anios.at(-1)!.nombre).toBe('2024');
    });

    it('sin datos no inventa nada', () => {
        expect(aniosSeguidos([])).toEqual([]);
        expect(decadasSeguidas([])).toEqual([]);
        expect(porOperador([])).toEqual([]);
    });

    it.each([
        [1, [0, 1]],
        [3, [0, 1, 2, 3]],
        [7, [0, 2, 4, 6, 8]],
        [40, [0, 10, 20, 30, 40]],
        [130, [0, 50, 100, 150]],
    ])('el eje para un máximo de %i usa números redondos', (maximo, esperado) => {
        expect(marcasDelEje(maximo)).toEqual(esperado);
    });

    it('el color va con el operador aunque cambie el orden, y el resto se agrupa', () => {
        const series = porOperador([
            { nombre: 'WOM', total: 5 },
            { nombre: 'Tigo', total: 3 },
            { nombre: 'ETB', total: 1 },
            { nombre: 'Claro', total: 1 },
        ]);
        expect(series.map((s) => [s.nombre, s.serie, s.total, s.porcentaje])).toEqual([
            ['Claro', 1, 1, 10],
            ['Tigo', 3, 3, 30],
            ['Otros', 4, 6, 60],
        ]);
    });
});
