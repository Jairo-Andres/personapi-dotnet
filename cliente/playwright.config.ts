import { defineConfig, devices } from '@playwright/test';

/** Para usar un Chromium ya instalado. */
const launchOptions = { executablePath: process.env['CHROMIUM'] || undefined };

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
    },
    projects: [
        { name: 'escritorio', use: { ...devices['Desktop Chrome'], launchOptions } },
        { name: 'móvil', use: { ...devices['Pixel 7'], launchOptions } },
        { name: 'firefox', use: { ...devices['Desktop Firefox'] } },
        { name: 'safari', use: { ...devices['Desktop Safari'] } },
        { name: 'iphone', use: { ...devices['iPhone 15'] } },
    ],
});
