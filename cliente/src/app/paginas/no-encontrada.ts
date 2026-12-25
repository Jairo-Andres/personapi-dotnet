import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
    selector: 'app-no-encontrada',
    imports: [RouterLink],
    template: `
        <div class="vacio">
            <h1>Esta página no existe</h1>
            <p><a class="boton" routerLink="/">Volver al inicio</a></p>
        </div>
    `,
})
export class NoEncontrada {}
