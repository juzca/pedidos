import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Validators, ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { UsuarioService } from '../../services/usuario.services';
import { Router} from '@angular/router'; // 1. Agregamos RouterLink

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule], // 2. Importamos RouterLink
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private fb = inject(FormBuilder);
  private usuarioService = inject(UsuarioService);
  private router = inject(Router);
  
  loginData = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    passwordHast: ['', [Validators.required]]
  });   
  onLogin() {
    if (this.loginData.valid) {
      console.log('Formulario válido, enviando datos al servicio...'); // Verifica que el formulario es válido
      this.usuarioService.login(this.loginData.value).subscribe({
        next: (res) => {
          console.log('Respuesta del servidor:', res); 
          if (res.codigo === 0) {
            localStorage.setItem('token', res.token);
            
            localStorage.setItem('user_rol', res.rol);
            this.router.navigate(['/dashboard']);
          } else {
            alert(res.respuesta);
          }
        },
        error: (err) => alert('Error de conexión')
      }); 
    }
  }

}

 

