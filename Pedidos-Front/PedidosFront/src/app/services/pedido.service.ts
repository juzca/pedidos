import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ConfigService } from './config.service';
@Injectable({
  providedIn: 'root'
})
export class PedidoService {
    private http = inject(HttpClient);
    private configService = inject(ConfigService);
    private apiUrl = `${this.configService.apiUrl}/Pedido`//'https://localhost:7283/api/Pedido'; // Basado en Swagger
    crearPedido(pedido: any) : Observable<any>{
        return this.http.post(this.apiUrl, pedido); //
    }

    crearPedidoDetalle(pedido: any) : Observable<any>{
      const api="/AddPedidoCompleto";
      return this.http.post(this.apiUrl+api, pedido);
    }

    obtenerPedidosPorCliente(clienteId: number) : Observable<any> {
        console.log('Obteniendo pedidos para clienteId:', clienteId);
        return this.http.get<any[]>(`${this.apiUrl}/pedidosXcliente/${clienteId}`); //
    }
    obtenerPedidoPorId(idPedido:number){
      console.log(this.apiUrl+"/pedido/"+idPedido);
      return this.http.get<any>(`${this.apiUrl}/pedido/${idPedido}`)
    }
    obtenerEstadisticas(clienteId:number): Observable<any> {
    // Obtenemos todos los pedidos para procesar el "Top Clientes"
    return this.http.get<any[]>(`${this.apiUrl}/pedidosXcliente/${clienteId}`).pipe(
      map(pedidos => {
        // Agrupamos totales por nombre de cliente
        const resumen = pedidos.reduce((acc: any, curr: any) => {
            console.log('Procesando pedido:', curr);
            console.log('Cliente asociado:', acc);
          const nombre = curr.cliente?.nombre || 'Desconocido';
          acc[nombre] = (acc[nombre] || 0) + curr.total;
          return acc;
        }, {});

        // Retornamos el formato que espera el Dashboard
        return {
          nombresClientes: Object.keys(resumen),
          totales: Object.values(resumen)
        };
      })
    );

  }
}