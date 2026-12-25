import { defineConfig, devices } from '@playwright/test';

/** Recorre la aplicación completa: Angular, API y base de datos. Hay que arrancarla antes. */
export default defineConfig({
    testDir: './e2e',
    forbidOnly: !!process.env['CI'],
    retries: 0,
    workers: 2,
    reporter: process.env['CI'] ? [['github'], ['html', { open: 'never' }]] : 'list',
    use: {
        baseURL: process.env['URL_BASE'] ?? 'http://localhost:5135',
        trace: 'retain-on-failure',
        launchOptions: { executablePath: process.env['CHROMIUM'] || undefined },
    },
    projects: [
        { name: 'escritorio', use: { ...devices['Desktop Chrome'] } },
        { name: 'móvil', use: { ...devices['Pixel 7'] } },
    ],
});
