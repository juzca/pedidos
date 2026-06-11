import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ConfigService {
  private http = inject(HttpClient);
  private config: any;

  // Este método carga el archivo
  cargarConfiguracion() {
    return firstValueFrom(
      this.http.get('assets/config.json')
    ).then(res => {
      this.config = res;
    });
  }

  get apiUrl(): string {
    return this.config?.apiUrl || 'https://localhost:7283/api';
  }
}