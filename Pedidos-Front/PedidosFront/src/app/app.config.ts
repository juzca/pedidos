import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideAppInitializer, inject } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { routes } from './app.routes';
import { ConfigService } from './services/config.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(),// para conexiones http, se inyecta el servicio HttpClient en los componentes que lo necesiten
    provideAppInitializer(() => {
      const configService = inject(ConfigService);
      return configService.cargarConfiguracion();
    })

  ]
};
