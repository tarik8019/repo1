export interface User {
  id: number;
  nombre: string;
  email: string;
}

export interface CreateUserDTO {
  nombre: string;
  email: string;

}