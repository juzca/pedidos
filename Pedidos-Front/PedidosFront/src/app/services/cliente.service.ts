import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ConfigService } from './config.service';
@Injectable({
  providedIn: 'root'
})
export class ClienteService {
    private http = inject(HttpClient);

    private configService = inject(ConfigService);
    private apiUrl = `${this.configService.apiUrl}/Cliente`//'https://localhost:7283/api/Cliente'; 

    crearCliente(cliente: any) : Observable<any>{
        return this.http.post(this.apiUrl, cliente); //
    }

    obtenerClientes() : Observable<any>{
        return this.http.get<any[]>(this.apiUrl);
    }
}