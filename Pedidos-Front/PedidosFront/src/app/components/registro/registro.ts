import { Component, EventEmitter, inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { UsuarioService } from '../../services/usuario.services';
import { Router } from '@angular/router';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './registro.html',
  styleUrl: './registro.css',
})
export class Registro {
  @Output() usuarioCreado = new EventEmitter<void>(); // Crea el emisor de eventos
  private fb = inject(FormBuilder);
  private usuarioService = inject(UsuarioService);
  private router = inject(Router);
  nuevoUsuario = {
    email: '',
    passwordHast: '',
    rol: 'Usuario', // Valor por defecto
    edad:0
  };
  nuevoUsuarioForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    passwordHast: ['', [Validators.required, Validators.minLength(6)]],
    rol: ['Usuario', Validators.required], // Campo para el rol
    edad: [0, Validators.required] // Campo para la edad
  });
  onSubmit() {
    if (this.nuevoUsuarioForm.valid) {
      this.usuarioService.registrar(this.nuevoUsuarioForm.value).subscribe({
        next: (response) => {
          this.usuarioCreado.emit(); // Emite el evento para notificar al padre
          console.log('Usuario registrado:', response);
          this.nuevoUsuarioForm.reset();
          
        },
        error: (err) => {
          console.error('Error en el registro:', err);
          alert('Error: Revisa si el email ya existe o el formato es incorrecto');
        }
      });
    }
  }
}
