import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { alCaducarLaSesion } from './caducada';
import { conSesion, soloAdministracion } from './guardias';
import { Sesion } from './sesion';

describe('sesión', () => {
    let http: HttpTestingController;
    let sesion: Sesion;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [
                provideRouter([]),
                provideHttpClient(withInterceptors([alCaducarLaSesion])),
                provideHttpClientTesting(),
            ],
        });
        http = TestBed.inject(HttpTestingController);
        sesion = TestBed.inject(Sesion);
    });

    async function entrar(): Promise<void> {
        const espera = sesion.entrar('ana', 'clave');
        http.expectOne('/api/Sesion').flush({ usuario: 'ana', rol: 'Editor', compartida: false, pista: '' });
        await espera;
    }

    it('sin sesión lleva a la entrada y recuerda la página', () => {
        const destino = TestBed.runInInjectionContext(() =>
            conSesion({} as never, { url: '/personas/7' } as never),
        );
        expect(String(destino)).toBe('/entrar?volver=%2Fpersonas%2F7');
    });

    it('con sesión deja pasar', async () => {
        await entrar();
        expect(sesion.puedeEditar()).toBe(true);
        expect(sesion.administra()).toBe(false);
        expect(TestBed.runInInjectionContext(() => conSesion({} as never, { url: '/' } as never))).toBe(true);
    });

    it('las cuentas solo se abren a quien administra', async () => {
        await entrar();
        const destino = TestBed.runInInjectionContext(() => soloAdministracion({} as never, {} as never));
        expect(String(destino)).toBe('/');
    });

    it('si caduca, la olvida y vuelve a la entrada', async () => {
        await entrar();
        const navegar = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

        TestBed.inject(HttpClient)
            .get('/api/Persona')
            .subscribe({ error: () => undefined });
        http.expectOne('/api/Persona').flush(null, { status: 401, statusText: 'Unauthorized' });

        expect(sesion.usuario()).toBeNull();
        expect(navegar).toHaveBeenCalledWith(['/entrar'], { queryParams: { volver: '/' } });
    });

    it('una contraseña incorrecta no cuenta como sesión caducada', async () => {
        const navegar = vi.spyOn(TestBed.inject(Router), 'navigate');
        const espera = sesion.entrar('ana', 'mala');
        http.expectOne('/api/Sesion').flush({ title: 'No' }, { status: 401, statusText: 'Unauthorized' });

        await expect(espera).rejects.toMatchObject({ status: 401 });
        expect(navegar).not.toHaveBeenCalled();
    });

    it('avisa si el servidor no responde, sin impedir que la aplicación arranque', async () => {
        const espera = sesion.cargar();
        http.expectOne('/api/Sesion').error(new ProgressEvent('error'));
        await espera;
        expect(sesion.sinConexion()).toBe(true);
    });
});
