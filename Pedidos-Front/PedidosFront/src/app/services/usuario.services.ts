import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ConfigService } from './config.service';

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  private http = inject(HttpClient);
  private configService = inject(ConfigService);
  private apiUrl = `${this.configService.apiUrl}/Usuario`;//'https://localhost:7283/api/Usuario';
  
  // El método que le faltaba a tu componente de Registro
  registrar(usuario: any): Observable<any> {
    // Apuntamos al método [HttpPost("register")] de tu C#
    return this.http.post(`${this.apiUrl}/register`, usuario);
  }
  login(credenciales: any): Observable<any> {
    console.log('Enviando credenciales:', credenciales); // Verifica que los datos se envían correctamente
    return this.http.post(`${this.apiUrl}/login`, credenciales);
  }
  obtenerUsuarios(): Observable<any> {
    return this.http.get<any[]>(this.apiUrl);
  }
  actualizarUsuario(usuario: any): Observable<any> {
    return this.http.put(this.apiUrl, usuario);
  }
}