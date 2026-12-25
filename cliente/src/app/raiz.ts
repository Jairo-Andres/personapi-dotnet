import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ListadoAvisos } from './piezas/listado-avisos';

@Component({
    selector: 'app-raiz',
    imports: [RouterOutlet, ListadoAvisos],
    template: `
        <router-outlet />
        <app-listado-avisos />
    `,
})
export class Raiz {}
