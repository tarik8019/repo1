import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from './../../_auth/auth.service';
import { StorageService } from './../../_auth/storage.service';

declare const google: any;

@Component({
  selector: 'app-login',
  standalone: true,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
  imports: [CommonModule]
})
export class LoginComponent implements OnInit {
  isLoggedIn = false;
  isLoginFailed = false;
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private storageService: StorageService
  ) {}

  ngOnInit(): void {
    this.renderGoogleButton();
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
        this.saveLoginData(res.result.token, res.result.user);
        this.redirectToHome();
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
  }

  private redirectToHome(): void {
    window.location.href = '/home';
  }

  private handleLoginError(err: any, defaultMessage: string): void {
    this.errorMessage = err.error?.errorMessages?.[0] || defaultMessage;
    this.isLoginFailed = true;
  }
}
