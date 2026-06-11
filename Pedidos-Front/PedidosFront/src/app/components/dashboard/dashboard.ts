import { Component, OnInit, inject, AfterViewInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { Registro } from '../registro/registro'; 
import { UsuarioService } from '../../services/usuario.services'; // Importamos el servicio
import { ClienteService } from '../../services/cliente.service'; 
import { PedidoService } from '../../services/pedido.service';

// Importaciones para el gráfico
import { BaseChartDirective, provideCharts, withDefaultRegisterables } from 'ng2-charts';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';
import { Cliente } from "../cliente/cliente";
import { Pedido } from "../pedido/pedido";

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, Registro, BaseChartDirective, Cliente, Pedido],
  providers: [provideCharts(withDefaultRegisterables())],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit, AfterViewInit {
  private router = inject(Router);
  private usuarioService = inject(UsuarioService);
  private clienteService = inject(ClienteService);
  private reporteService = inject(PedidoService);
  private pedidoService = inject(PedidoService);
  private cdr = inject(ChangeDetectorRef);
  
  rolUsuario: string | null = '';
  listaUsuarios: any[] = []; // Variable para almacenar los usuarios
  clienteSeleccionado: any = null;
  listaClientes: any[] = [];
  listaPedidosCliente: any[] = [];
  pedidoSeleccionado: any = null;
  // CONFIGURACIÓN DEL GRÁFICO
  public barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    indexAxis: 'y', // Barras horizontales para leer mejor los nombres de clientes
    plugins: {
      legend: { display: false },
      tooltip: {
        callbacks: {
          label: (context) => ` Total: $${context.parsed.x}` // Formato moneda en el tooltip
        }
      }
    }
  };
  public barChartType: ChartType = 'bar';
  public barChartData: ChartData<'bar'> = {
  labels: [], // Se llenará con los nombres de clientes
  datasets: [
    { 
      data: [], 
      label: 'Ventas por Cliente',
      backgroundColor: '#0d6efd',
      borderRadius: 5
    }
  ]
};
  ngAfterViewInit() {
    if (this.rolUsuario === 'Administrador' || this.rolUsuario === 'Admin') {
      setTimeout(() => {
        this.cargarUsuarios();
      }, 100);
    }
  }
  ngOnInit() {
    this.rolUsuario = localStorage.getItem('user_rol');
    
    if (!localStorage.getItem('token')) {
      this.router.navigate(['/login']);
    }
    if (this.rolUsuario === 'Usuario') {
      this.cargarClientes();
      this.actualizarGrafico();
    }
    // Si es admin, cargamos los usuarios inmediatamente
    
  }
   cargarUsuarios() {
    this.listaUsuarios = []; // Limpiamos la lista antes de cargar
    this.usuarioService.obtenerUsuarios().subscribe({
      next: (res) => {
        console.log('Respuesta recibida:', res);
        // Forzamos que listaUsuarios sea exactamente el array que viene
        this.listaUsuarios = [...res]; 
        this.cdr.detectChanges();
        this.cerrarModal('modalRegistro'); // Cerramos el modal después de cargar los usuarios
      },
      error: (err) => {
        console.error('Error al cargar:', err);
        this.listaUsuarios = [];
      }
    });
  }
  logout() {
    localStorage.clear();
    this.router.navigate(['/login']);
  }
  cerrarModal(modal:any) {
    const modalElement = document.getElementById(modal);
    if (modalElement) {
      const modalInstance = (window as any).bootstrap.Modal.getInstance(modalElement);
      if (modalInstance) {
        modalInstance.hide();
      }
    }
  }
  cargarClientes() {
    this.clienteService.obtenerClientes().subscribe(res => {
      this.listaClientes = [...res]; // Refresco automático del grid
      console.log ('Clientes cargados:', this.listaClientes);
      this.cdr.detectChanges(); // Forzamos a Angular a revisar la vista
    });
  }
  seleccionarCliente(cliente: any, modo: boolean) {
    this.clienteSeleccionado = cliente;
    if(!modo) 
      this.pedidoSeleccionado=null;
    if(cliente && cliente.id) {
      this.cargarPedidosDelCliente(cliente.id);
      this.onPedidoFinalizado();
    }
  }
  finalizarRegistroCliente() {
    // 1. Recargar la lista de clientes (esto refresca el grid automáticamente)
    this.cargarClientes(); 

    // 2. Cerrar el modal programáticamente
    this.cerrarModal('modalCliente');
  }
  onPedidoFinalizado() {
    // 1. Refrescar el gráfico de barras
    this.actualizarInforme();
    // 2. Refrescar la lista de pedidos del cliente actual (si la tienes visible)
    if (this.clienteSeleccionado) {
      this.cargarPedidosDelCliente(this.clienteSeleccionado.id);
    }
    // 3. Cerrar el modal del pedido
    this.cerrarModal('modalPedido');
  }
  cargarPedidosDelCliente(clienteId: number) {
    console.log('Cargando pedidos para clienteId:', clienteId);
    this.listaPedidosCliente = [];
    this.pedidoService.obtenerPedidosPorCliente(clienteId).subscribe({
      next: (res) => {
        console.log('Historial de pedidos recuperado:', res);
        
        // Si tu API devuelve el array directamente:
        this.listaPedidosCliente = [...res];
        
        // Si tu API usa una propiedad envoltorio (ej: $values):
        // this.listaPedidosCliente = res.$values || res;

        // Forzamos la detección de cambios para que la tabla se actualice
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error al obtener pedidos del cliente:', err);
        this.listaPedidosCliente = [];
      }
    });
  }
  verDetalle(pedido: any) {
    this.pedidoSeleccionado = pedido; // Pasamos el pedido completo con sus 'pedidoProductos'
  }
  actualizarGrafico() {
    if(this.clienteSeleccionado && this.clienteSeleccionado.id) {
      this.reporteService.obtenerEstadisticas(this.clienteSeleccionado.id).subscribe(data => {
        // Seteamos los nuevos datos al objeto de ng2-charts
        console.log('Datos para gráfico:', data);
        this.barChartData = {
          labels: data.nombresClientes,
          datasets: [{ data: data.totales, label: 'Ventas $' }]
        };
      });
    }
  }
  
  prepararNuevoPedido() {
    this.pedidoSeleccionado = null; // Reseteamos para que el componente entre en modo "Nuevo"
  }



// Función para actualizar el informe
  actualizarInforme() {
    if(this.clienteSeleccionado && this.clienteSeleccionado.id) {
      this.pedidoService.obtenerEstadisticas(this.clienteSeleccionado.id).subscribe({
        next: (data) => {
          // IMPORTANTE: Para que el gráfico se refresque, debemos crear una NUEVA referencia del objeto
          this.barChartData = {
            labels: data.nombresClientes,
            datasets: [{ 
              ...this.barChartData.datasets[0], 
              data: data.totales 
            }]
          };
          this.cdr.detectChanges(); // Forzamos a Angular a revisar la vista
        },
        error: (err) => console.error('Error al actualizar gráfico', err)
      });
    }
  }
  obtenerNombreEstado(estado: number): string {
    const estados: { [key: number]: string } = {
      0: 'Pendiente',
      1: 'Completado', 
      2: 'Cancelado'
    };
    return estados[estado] || 'Desconocido';
  }
}