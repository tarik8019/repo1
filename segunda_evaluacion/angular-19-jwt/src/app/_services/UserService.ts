import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { User, CreateUserDTO } from '../_models/User';
import { StorageService } from '../_auth/storage.service';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private readonly apiUrl = `http://localhost:7777/api/usuarios`;

  constructor(private http: HttpClient, private storageService: StorageService) {}

  private getAuthHeaders(): HttpHeaders {
    const token = this.storageService.getToken();
    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
    });
  }

  getUsers(): Observable<User[]> {
    const headers = this.getAuthHeaders();
    return this.http.get<User[]>(this.apiUrl, { headers })
      .pipe(catchError(this.handleError));
  }

  getUserById(id: number): Observable<User> {
    const headers = this.getAuthHeaders();
    return this.http.get<User>(`${this.apiUrl}/${id}`, { headers })
      .pipe(catchError(this.handleError));
  }

  addUser(user: CreateUserDTO): Observable<User> {
    const headers = this.getAuthHeaders();
    return this.http.post<User>(this.apiUrl, user, { headers })
      .pipe(catchError(this.handleError));
  }

  updateUser(user: User): Observable<User> {
    const headers = this.getAuthHeaders();
    return this.http.put<User>(`${this.apiUrl}/${user.id}`, user, { headers })
      .pipe(catchError(this.handleError));
  }

  deleteUser(id: number): Observable<void> {
    const headers = this.getAuthHeaders();
    return this.http.delete<void>(`${this.apiUrl}/${id}`, { headers })
      .pipe(catchError(this.handleError));
  }

  private handleError(error: any): Observable<never> {
    const errorMsg = error.error?.message || 'Error de servidor';
    console.error('[UserService Error]:', error);
    return throwError(() => new Error(errorMsg));
  }
}
