import { Component, OnInit } from '@angular/core';
import { UserService } from '../../_services/UserService';
import { User } from '../../_models/User';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [FormsModule, CommonModule, ReactiveFormsModule],
  templateUrl: './user-management.component.html',
  styleUrls: ['./user-management.component.css']
})
export class UserManagementComponent implements OnInit {
  users: User[] = [];
  userForm: FormGroup;
  editingUser: User | null = null;

  successMessage: string = '';
  errorMessage: string = '';

  constructor(private userService: UserService, private fb: FormBuilder) {
    this.userForm = this.fb.group({
      nombre: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: [''], // Opcional para creación
      role: ['']       // Opcional para creación
    });
  }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers() {
    this.userService.getUsers().subscribe({
      next: (users) => (this.users = users),
      error: () => this.showError('Error cargando usuarios'),
    });
  }

  submitForm() {
    if (this.userForm.invalid) return;

    const userData = this.userForm.value;

    if (this.editingUser) {
      const updatedUser: User = { ...this.editingUser, ...userData };
      this.userService.updateUser(updatedUser).subscribe({
        next: () => {
          this.loadUsers();
          this.resetForm();
          this.showSuccess('Usuario modificado correctamente.');
        },
        error: () => this.showError('Error al modificar usuario.')
      });
    } else {
      this.userService.addUser(userData).subscribe({
        next: () => {
          this.loadUsers();
          this.resetForm();
          this.showSuccess('Usuario añadido correctamente.');
        },
        error: (error) => {
          console.error(error);
          this.showError('Error al añadir usuario.')
        }
      });
    }
  }

  editUser(user: User) {
    this.editingUser = user;
    this.userForm.patchValue({
      nombre: user.nombre,
      email: user.email,
     
    });
    this.clearMessages();
  }

  deleteUser(id: number) {
    if (confirm('¿Seguro que quieres eliminar este usuario?')) {
      this.userService.deleteUser(id).subscribe({
        next: () => {
          this.loadUsers();
          this.showSuccess('Usuario eliminado correctamente.');
        },
        error: () => this.showError('Error al eliminar usuario.')
      });
    }
  }

  resetForm() {
    this.editingUser = null;
    this.userForm.reset();
    this.clearMessages();
  }

  // Métodos para mostrar mensajes y limpiarlos después de 4 segundos
  private showSuccess(message: string) {
    this.successMessage = message;
    this.errorMessage = '';
    this.autoClearMessages();
  }

  private showError(message: string) {
    this.errorMessage = message;
    this.successMessage = '';
    this.autoClearMessages();
  }

  private clearMessages() {
    this.successMessage = '';
    this.errorMessage = '';
  }

  private autoClearMessages() {
    setTimeout(() => {
      this.clearMessages();
    }, 4000);
  }
}
