import AxeBuilder from '@axe-core/playwright';
import { type Page, expect, test } from '@playwright/test';

async function entrar(page: Page, usuario = 'editor', clave = 'Editor-2026'): Promise<void> {
    await page.goto('/app/');
    await page.getByLabel('Usuario').fill(usuario);
    await page.getByLabel('Contraseña').fill(clave);
    await page.getByRole('button', { name: 'Entrar' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toContainText(/personas? registradas?/);
}

/** Una cédula libre: las pruebas de escritorio y móvil corren a la vez sobre la misma base. */
const cedulaNueva = () => `${8_000_000_000 + Math.floor(Math.random() * 900_000_000)}`;

test('crea a una persona con estudio y teléfono, y la elimina', async ({ page }) => {
    const cedula = cedulaNueva();
    await entrar(page);
    await page.getByRole('link', { name: 'Personas', exact: true }).click();
    await page.getByRole('button', { name: 'Agregar persona' }).click();
    await page.getByRole('dialog').getByLabel('Cédula').fill(cedula);
    await page.getByRole('dialog').getByLabel('Nombre').fill('Prueba');
    await page.getByRole('dialog').getByLabel('Apellido').fill('Completa');
    await page.getByRole('dialog').getByLabel('Género').selectOption({ label: 'Femenino' });
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByText('Persona guardada.')).toBeVisible();

    await page.getByRole('searchbox').fill(cedula);
    await expect(page).toHaveURL(new RegExp(`buscar=${cedula}`));
    await page.locator(`a[href$="/personas/${cedula}"]`).click();
    await expect(page.getByRole('heading', { name: 'Prueba Completa' })).toBeVisible();

    await page.getByRole('button', { name: 'Agregar estudio' }).click();
    await page.getByRole('dialog').getByLabel('Profesión').selectOption({ label: 'Medicina' });
    await page.getByRole('dialog').getByLabel('Universidad').fill('Universidad Nacional');
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('listitem').filter({ hasText: 'Medicina' })).toContainText(
        'Universidad Nacional',
    );

    await page.getByRole('button', { name: 'Agregar teléfono' }).click();
    await page.getByRole('dialog').getByLabel('Número').fill(cedula);
    await page.getByRole('dialog').getByLabel('Operador').fill('Tigo');
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('button', { name: `Eliminar ${cedula}` })).toBeVisible();

    // Con datos asociados no se puede borrar, y se explica por qué.
    await page.getByRole('button', { name: 'Eliminar', exact: true }).click();
    await page.getByRole('dialog').getByRole('button', { name: 'Eliminar' }).click();
    await expect(page.getByRole('alert')).toContainText('teléfonos o estudios registrados');
    await page.getByRole('button', { name: 'Cancelar' }).click();

    for (const registro of ['Medicina', cedula]) {
        await page.getByRole('button', { name: `Eliminar ${registro}` }).click();
        await page.getByRole('dialog').getByRole('button', { name: 'Eliminar' }).click();
        await expect(page.getByRole('button', { name: `Eliminar ${registro}` })).toBeHidden();
    }
    await page.getByRole('button', { name: 'Eliminar', exact: true }).click();
    await page.getByRole('dialog').getByRole('button', { name: 'Eliminar' }).click();
    await expect(page).toHaveURL(/\/app\/personas$/);
});

test('si otra persona cambió el registro, avisa y no lo pisa', async ({ page, request }) => {
    const cc = Number(cedulaNueva());
    const entrada = await request.post('/api/Auth/login', {
        data: { usuario: 'editor', clave: 'Editor-2026' },
    });
    const headers = { Authorization: `Bearer ${(await entrada.json()).token}` };
    const persona = { cc, nombre: 'Original', apellido: 'Compartida', genero: 'F' };
    await request.post('/api/Persona', { data: persona, headers });

    await entrar(page);
    await page.goto(`/app/personas/${cc}`);
    await page.getByRole('button', { name: 'Editar', exact: true }).click();
    await page.getByRole('dialog').getByLabel('Nombre').fill('Mía');
    await request.put(`/api/Persona/${cc}`, { data: { ...persona, nombre: 'Ajena' }, headers });
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('alert')).toContainText('Alguien cambió estos datos');

    // Al cerrar se ven los datos actuales, y desde ellos sí se puede guardar.
    await page.getByRole('button', { name: 'Cancelar' }).click();
    await expect(page.getByRole('heading', { name: 'Ajena Compartida' })).toBeVisible();
    await page.getByRole('button', { name: 'Editar', exact: true }).click();
    await page.getByRole('dialog').getByLabel('Nombre').fill('Mía');
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('heading', { name: 'Mía Compartida' })).toBeVisible();
    await request.delete(`/api/Persona/${cc}`, { headers });
});

test('encuentra un teléfono entre todas las personas y lleva a su dueño', async ({ page }) => {
    await entrar(page, 'lector', 'Lector-2026');
    await page.getByRole('link', { name: 'Teléfonos' }).click();
    const primero = page.getByRole('main').getByRole('listitem').first();
    const numero = await primero.getByRole('heading').innerText();
    const duenio = await primero.getByRole('link').innerText();
    await page.getByRole('searchbox').fill(numero);
    await expect(page.getByRole('status').filter({ hasText: '1 teléfono' })).toBeVisible();
    await page.getByRole('main').getByRole('link', { name: duenio }).click();
    await expect(page.getByRole('heading', { level: 1, name: duenio })).toBeVisible();
    await expect(page.getByText(numero)).toBeVisible();
});

test('administra cuentas, y cada quien cambia su contraseña', async ({ page }) => {
    const nombre = `prueba-${cedulaNueva()}`;
    await entrar(page, 'admin', 'Admin-2026!');
    await page.getByRole('link', { name: /Mi cuenta/ }).click();
    await page.getByRole('link', { name: 'Gestionar usuarios' }).click();
    await page.getByRole('button', { name: 'Agregar usuario' }).click();
    const dialogo = page.getByRole('dialog');
    await dialogo.getByLabel('Usuario').fill(nombre);
    await dialogo.getByLabel('Contraseña').fill('sin-mayusculas-1');
    await dialogo.getByRole('button', { name: 'Guardar' }).click();
    await expect(dialogo).toContainText('Falta una letra mayúscula.');
    await dialogo.getByLabel('Contraseña').fill('Primera-2026');
    await dialogo.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByText('Usuario creado.')).toBeVisible();

    await page.getByRole('searchbox').fill(nombre);
    await page.getByRole('button', { name: `Editar ${nombre}` }).click();
    await dialogo.getByLabel('Rol').selectOption({ label: 'Editor: también agrega, edita y elimina' });
    await dialogo.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('listitem').filter({ hasText: nombre })).toContainText('Editor');
    await page.getByRole('button', { name: 'Salir' }).click();

    await entrar(page, nombre, 'Primera-2026');
    await page.goto('/app/usuarios');
    await expect(page).toHaveURL(/\/app\/$/);
    await page.getByRole('link', { name: /Mi cuenta/ }).click();
    await page.getByRole('button', { name: 'Cambiar contraseña' }).click();
    await dialogo.getByLabel('Contraseña actual').fill('Primera-2026');
    await dialogo.getByLabel('Contraseña nueva', { exact: true }).fill('Segunda-2026');
    await dialogo.getByLabel('Repite la contraseña nueva').fill('Otra-2026-x');
    await dialogo.getByRole('button', { name: 'Cambiar' }).click();
    await expect(dialogo).toContainText('No coincide con la contraseña nueva.');
    await dialogo.getByLabel('Repite la contraseña nueva').fill('Segunda-2026');
    await dialogo.getByRole('button', { name: 'Cambiar' }).click();
    await expect(page.getByText('Contraseña cambiada.')).toBeVisible();
    await page.getByRole('button', { name: 'Salir' }).click();
    await entrar(page, nombre, 'Segunda-2026');
    await page.getByRole('button', { name: 'Salir' }).click();

    await entrar(page, 'admin', 'Admin-2026!');
    await page.goto(`/app/usuarios?buscar=${nombre}`);
    await page.getByRole('button', { name: `Eliminar ${nombre}` }).click();
    await dialogo.getByRole('button', { name: 'Eliminar' }).click();
    await expect(page.getByText(`Ninguno coincide con «${nombre}».`)).toBeVisible();
});

test('un error del servidor aparece junto a su campo', async ({ page }) => {
    await entrar(page);
    await page.getByRole('button', { name: 'Agregar persona' }).click();
    await page.getByRole('dialog').getByLabel('Cédula').fill('123456');
    await page.getByRole('dialog').getByLabel('Nombre').fill('Otra');
    await page.getByRole('dialog').getByLabel('Apellido').fill('Persona');
    await page.getByRole('dialog').getByLabel('Género').selectOption({ label: 'Masculino' });
    await page.getByRole('button', { name: 'Guardar' }).click();
    await expect(page.getByRole('dialog')).toContainText('Ya hay una persona registrada con esa cédula.');
});

test('un lector consulta, pero no ve cómo editar', async ({ page }) => {
    await entrar(page, 'lector', 'Lector-2026');
    await page.goto('/app/personas/123456');
    await expect(page.getByRole('heading', { name: 'Juan Pérez' })).toBeVisible();
    await expect(page.getByText('Ingeniería de Sistemas')).toBeVisible();
    await expect(page.getByRole('button', { name: /Agregar|Editar|Eliminar/ })).toHaveCount(0);
});

test('una dirección interna pide entrar y después lleva a ella', async ({ page }) => {
    await page.goto('/app/personas/234567');
    await page.getByLabel('Usuario').fill('lector');
    await page.getByLabel('Contraseña').fill('Lector-2026');
    await page.getByRole('button', { name: 'Entrar' }).click();
    await expect(page.getByRole('heading', { name: 'Julián López' })).toBeVisible();
});

for (const modo of ['light', 'dark'] as const) {
    test(`todas las pantallas son accesibles y caben, en modo ${modo}`, async ({ page }) => {
        const problemas: string[] = [];
        page.on('pageerror', (error) => problemas.push(error.message));
        page.on('console', (mensaje) => mensaje.type() === 'error' && problemas.push(mensaje.text()));
        await page.emulateMedia({ colorScheme: modo, reducedMotion: 'reduce' });

        const revisar = async (pantalla: string) => {
            const { violations } = await new AxeBuilder({ page })
                .withTags(['wcag2a', 'wcag2aa', 'wcag21aa'])
                .analyze();
            expect(violations.map((v) => `${pantalla}: ${v.id} ${v.nodes[0].target}`)).toEqual([]);
            const sobra = await page.evaluate(() => document.documentElement.scrollWidth - innerWidth);
            expect(sobra, `${pantalla} se desborda`).toBeLessThanOrEqual(0);
        };

        await page.goto('/app/entrar');
        await expect(page.getByRole('heading', { name: 'Registro de personas' })).toBeVisible();
        await revisar('entrar');
        await entrar(page, 'admin', 'Admin-2026!');
        await revisar('inicio');
        for (const [ruta, titulo] of [
            ['personas', 'Personas'],
            ['personas/123456', 'Juan Pérez'],
            ['profesiones', 'Profesiones'],
            ['telefonos', 'Teléfonos'],
            ['historial', 'Historial'],
            ['cuenta', 'Mi cuenta'],
            ['usuarios', 'Usuarios'],
            ['no-existe', 'Esta página no existe'],
        ]) {
            await page.goto(`/app/${ruta}`);
            await expect(page.getByRole('heading', { level: 1, name: titulo })).toBeVisible();
            await expect(page.locator('.cargando')).toHaveCount(0);
            await revisar(ruta);
        }
        expect(problemas).toEqual([]);
    });
}
