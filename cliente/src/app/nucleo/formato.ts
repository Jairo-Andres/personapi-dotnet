const NUMERO = new Intl.NumberFormat('es-CO');
const DIA = new Intl.DateTimeFormat('es-CO', { day: 'numeric', month: 'long', year: 'numeric' });
const MES = new Intl.DateTimeFormat('es-CO', { month: 'long', year: 'numeric', timeZone: 'UTC' });
const HORA = new Intl.DateTimeFormat('es-CO', { hour: 'numeric', minute: '2-digit' });

export const numero = (valor: number): string => NUMERO.format(valor);
export const dia = (fecha: string): string => DIA.format(new Date(fecha));
export const hora = (fecha: string): string => HORA.format(new Date(fecha));
/** Para fechas sin hora, que JavaScript interpreta en UTC. */
export const mes = (fecha: string): string => MES.format(new Date(fecha));

export const iniciales = (nombre: string, apellido: string): string =>
    ((nombre.trim()[0] ?? '') + (apellido.trim()[0] ?? '')).toUpperCase();

export const cuenta = (total: number, singular: string, plural: string): string =>
    `${numero(total)} ${total === 1 ? singular : plural}`;
