import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import type { SesionActual } from './modelos';

const NADIE: SesionActual = { usuario: null, rol: null, compartida: false, pista: '' };

/** Quién usa la aplicación. La sesión está en una cookie que este código no puede leer. */
@Injectable({ providedIn: 'root' })
export class Sesion {
    private readonly http = inject(HttpClient);
    private readonly actual = signal(NADIE);

    readonly usuario = computed(() => this.actual().usuario);
    readonly rol = computed(() => this.actual().rol);
    readonly compartida = computed(() => this.actual().compartida);
    readonly administra = computed(() => this.rol() === 'Administrador');
    readonly puedeEditar = computed(() => this.rol() === 'Editor' || this.administra());
    readonly pista = computed(() => this.actual().pista);
    readonly sinConexion = signal(false);

    async cargar(): Promise<void> {
        try {
            this.actual.set(await firstValueFrom(this.http.get<SesionActual>('/api/Sesion')));
            this.sinConexion.set(false);
        } catch {
            this.sinConexion.set(true);
        }
    }

    async entrar(usuario: string, clave: string): Promise<void> {
        this.actual.set(
            await firstValueFrom(this.http.post<SesionActual>('/api/Sesion', { usuario, clave })),
        );
        this.sinConexion.set(false);
    }

    async salir(): Promise<void> {
        await firstValueFrom(this.http.delete('/api/Sesion'));
        await this.cargar();
    }

    olvidar(): void {
        this.actual.update((sesion) => ({ ...NADIE, pista: sesion.pista }));
    }
}
