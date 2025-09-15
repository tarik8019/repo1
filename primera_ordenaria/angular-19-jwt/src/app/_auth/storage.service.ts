import { Injectable } from '@angular/core';
import { AngularInfoUser } from '../_models/AngularInfoUser';

@Injectable({
  providedIn: 'root',
})
export class StorageService {
  constructor() {}

  // Devuelve el token fijo desde AngularInfoUser
  getToken(): string {
    return AngularInfoUser.token;
  }

  // Devuelve el usuario fijo desde AngularInfoUser
  getUser(): any {
    return AngularInfoUser;
  }

  // Siempre devuelve true (ya que no hay login real)
  isLoggedIn(): boolean {
    return true;
  }
}
