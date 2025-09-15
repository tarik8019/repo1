import { Component, OnInit, AfterViewInit, NgZone } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';


import { AuthService } from './../../_auth/auth.service';
import { StorageService } from './../../_auth/storage.service';

declare const google: any;

@Component({
  selector: 'app-login',
  standalone: true,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  imports: [CommonModule, FormsModule]
})
export class LoginComponent implements OnInit, AfterViewInit {
  form = { email: '', password: '' };
  isLoggedIn = false;
  isLoginFailed = false;
  errorMessage = '';
  roles: string[] = [];

  constructor(
    private authService: AuthService,
    private storageService: StorageService,
    private router: Router,
    private ngZone: NgZone
  ) {}

  ngOnInit(): void {
    const user = this.storageService.getUser();
    if (user) {
      this.isLoggedIn = true;
      this.roles = user.roles || [];
      // Solo redirigir si aún no estás en /home
      this.router.navigate(['/home']).then(success => {
        console.log('Redirigido automáticamente porque ya estaba logueado.');
      }).catch(err => {
        console.error('Error al redirigir automáticamente:', err);
      });
    }
  }

  ngAfterViewInit(): void {
    this.renderGoogleButton();
  }

  onSubmit(form: NgForm): void {
  if (form.invalid) return;

  const { email, password } = this.form;

  console.log('Datos enviados para login:', { email, password }); // <-- aquí también para verificar datos

  this.authService.login(email, password).subscribe({
    next: (res) => {
      console.log('Login success response:', res);

      const token = res.token ?? res.result?.token;
      const user = res.user ?? res.result?.user;

      if (token && user) {
        this.saveLoginData(token, user);
        this.redirectToHome();
      } else {
        console.error('Formato de respuesta inesperado:', res);
        this.handleLoginError({ error: { errorMessages: ['Respuesta inválida del servidor'] } }, '');
      }
    },
    error: (err) => {
      console.error('Error completo recibido:', err);
      this.handleLoginError(err, 'Error al iniciar sesión');
    }
  });
}


  renderGoogleButton(): void {
    google.accounts.id.initialize({
      client_id: '759707007735-8fmepg5sea5n3o5kvck566op910e4d48.apps.googleusercontent.com',
      callback: this.handleCredentialResponse.bind(this)
    });

    google.accounts.id.renderButton(
      document.getElementById('google-button'),
      { theme: 'outline', size: 'large', width: '100%' }
    );
  }

  handleCredentialResponse(response: any): void {
    const idToken = response.credential;

    this.authService.googleLogin(idToken).subscribe({
      next: (res) => {
        console.log('Google login response:', res);
        const token = res.result?.token;
        const user = res.result?.user;

        if (token && user) {
          this.saveLoginData(token, user);
          this.redirectToHome();
        } else {
          console.error('Respuesta de Google inválida:', res);
          this.handleLoginError({ error: { errorMessages: ['Error en respuesta de Google'] } }, '');
        }
      },
      error: (err) => {
        this.handleLoginError(err, 'Error con autenticación de Google');
      }
    });
  }

  private saveLoginData(token: string, user: any): void {
    this.storageService.saveToken(token);
    this.storageService.saveUser(user);
    this.isLoggedIn = true;
    this.isLoginFailed = false;
    this.roles = user.roles || [];
    console.log('Datos guardados en StorageService.');
  }

  private redirectToHome(): void {
    this.ngZone.run(() => {
      this.router.navigate(['/home']).then(success => {
        if (success) {
          console.log('Navegación a /home completada.');
        } else {
          console.warn('La navegación a /home falló.');
        }
      }).catch(err => {
        console.error('Error al navegar a /home:', err);
      });
    });
  }

  private handleLoginError(err: any, defaultMessage: string): void {
    this.errorMessage = err.error?.errorMessages?.[0] || defaultMessage || 'Error desconocido.';
    this.isLoginFailed = true;
    console.error('Login fallido:', this.errorMessage);
  }
}
