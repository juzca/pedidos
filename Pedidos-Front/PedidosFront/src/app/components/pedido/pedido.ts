import { Component, Input, Output, EventEmitter, inject, OnInit, ChangeDetectorRef, input,OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule} from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, FormArray } from '@angular/forms';
import { PedidoService } from '../../services/pedido.service';
import { ProductoService } from '../../services/producto.service';

@Component({
  selector: 'app-pedido',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './pedido.html',
  styleUrl: './pedido.css',
  standalone: true,
})
export class Pedido implements OnInit{
  @Input() cliente: any = null; 
  @Input() pedidoParaVisualizar: any = null;
  @Output() pedidoGuardado = new EventEmitter<void>();
  private fb = inject(FormBuilder);
  private pedidoService = inject(PedidoService);
  private productoService = inject(ProductoService);
  private cdr = inject(ChangeDetectorRef);
  isReadOnly: boolean = false; // Flag para controlar la vista

  pedidoForm!: FormGroup;
  listaProductosMaestros: any[] = [];
  ngOnInit() {
    this.cargarProductos();
    this.initForm();
    if (this.pedidoParaVisualizar) {
      this.isReadOnly = true;
      this.cargarDatosEnFormulario(this.pedidoParaVisualizar);
    }
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes['pedidoParaVisualizar'] && this.pedidoParaVisualizar) {
      this.cargarDatosEnFormulario(this.pedidoParaVisualizar);
    } else if (changes['pedidoParaVisualizar'] && !this.pedidoParaVisualizar) {
      this.isReadOnly = false;
      if (this.pedidoForm) {
        this.pedidoForm.enable();
        this.initForm(); // Reinicia a limpio
      }
    }
  }
  cargarDatosEnFormulario(data: any) {
    // 1. Llenamos los datos maestros
    this.pedidoForm.patchValue({
      fechaPedido: data.fechaPedido.substring(0, 10),
      total: data.total
    });

    // 2. Limpiamos y llenamos el FormArray de detalles
    const detallesArray = this.pedidoForm.get('detalles') as FormArray;
    detallesArray.clear(); // Por seguridad
    console.log("para visualizacion");
    
    this.pedidoService.obtenerPedidoPorId(data.id).subscribe({
      next: (resp)=>{
        
        resp.pedidoProductos.forEach((element :any)=> {
          var productoItem = this.listaProductosMaestros.find(p=>p.id==element.productoId)
          console.log(productoItem)
          detallesArray.push(this.fb.group({
             productoId: [element.productoId],
             cantidad: [element.cantidad],
             producto:productoItem,
             precio: [productoItem?.precio || 0],
             subtotal:[element.cantidad * (productoItem?.precio || 0)],
             
          }));
        });
      }
    });
    
    // 3. Deshabilitamos el formulario completo para modo lectura
    this.pedidoForm.disable(); 
  }
  initForm() {
    this.pedidoForm = this.fb.group({
      fechaPedido: [new Date().toISOString().substring(0, 10), Validators.required],
      total: [0],
      detalles: this.fb.array([]) // Aquí se guardarán los productos seleccionados
    });
  }
  cargarProductos() {
    this.productoService.obtenerProductos().subscribe({
      next:(prods) => {
        console.log('Productos obtenidos del servicio:', prods);
        this.listaProductosMaestros = prods;
        this.cdr.detectChanges(); // Forzamos la detección de cambios para actualizar la vista
      }
    });
  }

  guardarPedido() {
    if (this.pedidoForm.valid && this.cliente) {
      const nuevoPedido = {
        clienteId: this.cliente.id,
        fechaPedido: this.pedidoForm.value.fechaPedido,
        total: this.pedidoForm.value.total,
        estado: 2
      };
      const nuevodetalles=this.detalles.controls.map(item=>({
          productoId:item.get("productoId")?.value,
          cantidad:item.get("cantidad")?.value
      }))
      const pedidoConsolidado={
        pedido: nuevoPedido,
        detalle:nuevodetalles
      }
      console.log('Creando pedido:', pedidoConsolidado);
      this.pedidoService.crearPedidoDetalle(pedidoConsolidado).subscribe({
        next: (pedido: any) => {
          console.log("Guardado con exito", pedido);
          this.pedidoForm.reset({
            fechaPedido: new Date().toISOString().substring(0, 10),
            estado: 'Pendiente'
          });
          this.detalles.controls=[];
          this.pedidoGuardado.emit();
        },
        error: (err) => {
          console.error('Error:', err);
          alert('❌ Error al crear pedido');
        }
      });
    }
  }
  get detalles(): FormArray{
    return this.pedidoForm.get('detalles') as FormArray;
  }
  agregarProducto() {
    const detalleForm = this.fb.group({
      productoId: [null, Validators.required],
      cantidad: [1, [Validators.required, Validators.min(1)]],
      precio: [0],
      subtotal: [0]
    });
    this.detalles.push(detalleForm); 
    //Forzamos la deteccion en el siguiente tick del event loop
    this.cdr.detectChanges();
    
  }
  removerProducto(i: number) {
    this.detalles.removeAt(i);
    this.actualizarTotalVenta();
  }

  actualizarTotalVenta() {
  // Sumamos el valor del campo 'subtotal' de cada fila en el FormArray
  const totalCalculado = this.detalles.controls.reduce((acc, control) => {
    const subtotal = control.get('subtotal')?.value || 0;
    return acc + subtotal;
  }, 0);

  // Actualizamos el campo 'total' del formulario principal
  this.pedidoForm.patchValue({ 
    total: totalCalculado 
  });

  // Forzamos la detección de cambios para que la vista se actualice inmediatamente
  this.cdr.detectChanges();
}

  onProductoSeleccionado(i: number, event: any) {
    const fila = this.detalles.at(i);
    const productoId = Number(event.target.value.split(': ')[1] || event.target.value);
    //alert(productoId)
    const prod = this.listaProductosMaestros.find(lp=>lp.id ==productoId);
   
    if (prod) {
      fila.patchValue({
        productoId: prod.id,
        cantidad: 1,
        precio: prod.precio,
        subtotal: prod.precio
      },{ emitEvent: false });
      this.actualizarTotalVenta();
    }
  }
  calcularSubtotalFila(i: number, event: any) {
    const fila =  this.detalles.at(i);
    const cant = event.target.value || 0;
    const prec = fila?.get('precio')?.value || 0;
    const sub = cant * prec;
    fila?.get('subtotal')?.setValue(sub,{emitEvent:false});
    this.actualizarTotalVenta();
  }
  
  actualizarTotal() {
    const total = this.detalles.controls.reduce((sum, detalle) => {
      const cantidad = detalle.get('cantidad')?.value || 0;
      const precioUnitario = detalle.get('precio')?.value || 0;
      return sum + (cantidad * precioUnitario);
    }, 0);
    this.pedidoForm.patchValue({ total });  
  }
  trackFila(index: number) { return index; }
  trackProducto(index: number, producto: any) { return producto.id; }
}

  
  
 
  
