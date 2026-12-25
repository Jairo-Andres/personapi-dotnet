import { Component, input } from '@angular/core';

const TRAZOS = {
    inicio: 'M4 11l8-7 8 7v9h-5v-6H9v6H4z',
    personas:
        'M3 5h18v14H3zM8.500 12a2 2 0 100-4 2 2 0 000 4zM5.500 16c.3-1.700 1.400-2.500 3-2.500s2.700.8 3 2.500M14.500 9.500H18M14.500 13H18',
    profesiones: 'M3 8h18v11H3zM8 8V5h8v3M3 13h18M12 12v2',
    historial: 'M4 12a8 8 0 108-8 8 8 0 00-6.500 3.300M5 3v4.500h4.500M12 8v4.500l3 2',
    mas: 'M12 5v14M5 12h14',
    editar: 'M4 20l1-4.500L16 4.500l3.500 3.500L8.500 19zM13.500 7l3.500 3.500',
    borrar: 'M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13M10 11v5M14 11v5',
    telefono: 'M7 3h10v18H7zM11 17.500h2',
    usuarios:
        'M9 11a3.500 3.500 0 100-7 3.500 3.500 0 000 7zM2.500 20c.4-4 2.900-6 6.500-6s6.100 2 6.500 6M15.500 4.300a3.500 3.500 0 010 6.400M18 14.500c2 .8 3.200 2.600 3.500 5.500',
    llave: 'M14.500 14a5 5 0 10-4.700-3.300L3 17.500V21h3.500l1-1v-2h2l2.200-2.200M15.500 8.500h.01',
    estudio: 'M2 9l10-5 10 5-10 5zM6 11.500V17c3.500 2.500 8.500 2.500 12 0v-5.500M22 9v6',
    buscar: 'M10.500 17a6.500 6.500 0 100-13 6.500 6.500 0 000 13zM15.500 15.500L21 21',
    volver: 'M19 12H5M11 6l-6 6 6 6',
    siguiente: 'M5 12h14M13 6l6 6-6 6',
    cerrar: 'M6 6l12 12M18 6L6 18',
    salir: 'M10 4H4v16h6M9 12h12M17 8l4 4-4 4',
    sol: 'M12 16a4 4 0 100-8 4 4 0 000 8zM12 2v2.500M12 19.500V22M2 12h2.500M19.500 12H22M5 5l1.700 1.700M17.300 17.300L19 19M5 19l1.700-1.700M17.300 6.700L19 5',
    luna: 'M20 14.500A8.500 8.500 0 119.500 4a7 7 0 0010.500 10.500z',
} as const;

export type NombreIcono = keyof typeof TRAZOS;

@Component({
    selector: 'app-icono',
    host: { 'aria-hidden': 'true' },
    template: `<svg viewBox="0 0 24 24" fill="none"><path [attr.d]="trazos[nombre()]" /></svg>`,
})
export class Icono {
    readonly nombre = input.required<NombreIcono>();
    protected readonly trazos = TRAZOS;
}
