import { bootstrapApplication } from '@angular/platform-browser';
import { configuracion } from './app/configuracion';
import { Raiz } from './app/raiz';

bootstrapApplication(Raiz, configuracion).catch((error) => console.error(error));
