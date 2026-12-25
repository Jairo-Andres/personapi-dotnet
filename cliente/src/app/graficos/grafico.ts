import { Component, input } from '@angular/core';

/** Título, dibujo y la misma información en una tabla. */
@Component({
    selector: 'app-grafico',
    host: { class: 'grafico' },
    template: `
        <h2>{{ titulo() }}</h2>
        @if (filas().length === 0) {
            <p class="tenue">Todavía no hay datos para este gráfico.</p>
        } @else {
            <ng-content />
            <details>
                <summary>Ver como tabla</summary>
                <table>
                    <thead>
                        <tr>
                            @for (columna of columnas(); track $index) {
                                <th scope="col">{{ columna }}</th>
                            }
                        </tr>
                    </thead>
                    <tbody>
                        @for (fila of filas(); track $index) {
                            <tr>
                                @for (celda of fila; track $index) {
                                    <td>{{ celda }}</td>
                                }
                            </tr>
                        }
                    </tbody>
                </table>
            </details>
        }
    `,
})
export class Grafico {
    readonly titulo = input.required<string>();
    readonly columnas = input.required<string[]>();
    readonly filas = input.required<(string | number)[][]>();
}
