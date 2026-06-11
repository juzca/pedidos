import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ConfigService } from './config.service';
@Injectable({
  providedIn: 'root'
})
export class ProductoService{
    private http = inject(HttpClient);
     private configService = inject(ConfigService);
    private apiUrl = `${this.configService.apiUrl}/Producto`;//'https://localhost:7283/api/Producto';

    obtenerProductos() : Observable<any>{
        return this.http.get<any[]>(this.apiUrl);
    }
}