import { Component, OnInit } from '@angular/core';
import { StorageService } from './_auth/storage.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  standalone: true,
  imports: [RouterOutlet, RouterLinkActive, RouterLink, CommonModule, FormsModule]
})
export class AppComponent implements OnInit {
  isLoggedIn = true;
  showProfesorBoard = false;
  email = '';

  constructor(private storageService: StorageService) {}

  ngOnInit(): void {
    const user = this.storageService.getUser();

    this.showProfesorBoard = user?.roles?.includes('profesor') ?? false;
    this.email = user?.email ?? '';
  }
}
