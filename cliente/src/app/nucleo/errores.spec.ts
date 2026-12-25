import { HttpErrorResponse } from '@angular/common/http';
import { leerFallo } from './errores';

const respuesta = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

describe('leerFallo', () => {
    it('lleva cada error de validación a su campo', () => {
        const fallo = leerFallo(
            respuesta(400, { title: 'One or more…', errors: { Cc: ['Ya existe.'], CcPer: ['No.'] } }),
        );
        expect(fallo.campos).toEqual({ cc: 'Ya existe.', ccPer: 'No.' });
    });

    it('muestra el motivo de un conflicto', () => {
        expect(leerFallo(respuesta(409, { title: 'Tiene teléfonos.' })).mensaje).toBe('Tiene teléfonos.');
    });

    it('no enseña detalles de un error interno', () => {
        expect(leerFallo(respuesta(500, { title: 'SqlException' })).mensaje).not.toContain('Sql');
    });

    it('distingue la falta de conexión', () => {
        expect(leerFallo(respuesta(0, null)).mensaje).toContain('conexión');
    });
});
