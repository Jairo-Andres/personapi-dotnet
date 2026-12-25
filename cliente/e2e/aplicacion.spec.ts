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
        await entrar(page, 'lector', 'Lector-2026');
        await revisar('inicio');
        for (const [ruta, titulo] of [
            ['personas', 'Personas'],
            ['personas/123456', 'Juan Pérez'],
            ['profesiones', 'Profesiones'],
            ['historial', 'Historial'],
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
