import { Component, EventEmitter, Output, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ClienteService } from '../../services/cliente.service';

@Component({
  selector: 'app-cliente',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './cliente.html',
  styleUrl: './cliente.css',
})
export class Cliente {
  @Output() clienteGuardado = new EventEmitter<void>(); // Avisa al Dashboard
  
  private fb = inject(FormBuilder);
  private clienteService = inject(ClienteService);

  // Formulario limpio basado en tu Swagger
  nuevoClienteForm = this.fb.group({
    nombre: ['', [Validators.required, Validators.minLength(3)]],
    apellido: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    telefono: ['', [Validators.required, Validators.pattern('^[0-9]+$')]]
  });

  onGuardar() {
    if (this.nuevoClienteForm.valid) {
      // Usamos el método correcto del servicio
      this.clienteService.crearCliente(this.nuevoClienteForm.value).subscribe({
        next: () => {
          alert('✅ Cliente registrado con éxito');
          this.clienteGuardado.emit(); // Notifica al Dashboard para refrescar el grid
          this.nuevoClienteForm.reset();
        },
        error: (err) => {
          console.error('Error al registrar:', err);
          alert('❌ Error al guardar el cliente');
        }
      });
    }
  }
}