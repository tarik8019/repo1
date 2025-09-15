import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private readonly BASE_URL = 'http://localhost:7777/auth/User';

  constructor(private http: HttpClient) {}

  // Registrar un nuevo usuario
  register(user: any): Observable<any> {
    return this.http.post(`${this.BASE_URL}/register`, user);
  }

  // Iniciar sesión
  login(credentials: any): Observable<any> {
    return this.http.post(`${this.BASE_URL}/login`, credentials);
  }

  // Obtener todos los usuarios
  getUsers(): Observable<any[]> {
    return this.http.get<any[]>(this.BASE_URL);
  }

  // Obtener un usuario por ID
  getUserById(id: string): Observable<any> {
    return this.http.get(`${this.BASE_URL}/${id}`);
  }

  // Actualizar un usuario
  updateUser(user: any): Observable<any> {
    return this.http.put(`${this.BASE_URL}/update`, user);
  }

  // Eliminar un usuario
  deleteUser(id: string): Observable<any> {
    return this.http.delete(`${this.BASE_URL}/${id}`);
  }

  getAdminBoard() {
  return this.http.get(`${this.BASE_URL}/admin`, {
    responseType: 'text',
  });
}


}
