import { Component, OnInit  } from '@angular/core';
import { Subscription } from 'rxjs';
import { StorageService } from './_auth/storage.service';
import { AuthService } from './_auth/auth.service';
import { EventBusService } from './_shared/event-bus.service';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  imports: [RouterOutlet,RouterLinkActive, RouterLink, CommonModule, FormsModule],
    standalone : true
})
export class AppComponent implements OnInit{
  private roles: string[] = [];
  isLoggedIn = false;
  showProfesorBoard = false;
  showAdminBoard = false;
  showModeratorBoard = false;
  email?: string;

  eventBusSub?: Subscription;

  constructor(
    private storageService: StorageService,
    private authService: AuthService,
    private eventBusService: EventBusService
  ) { }

  ngOnInit(): void {
  this.isLoggedIn = this.storageService.isLoggedIn();

  if (this.isLoggedIn) {
    const user = this.storageService.getUser();
    this.roles = user?.roles ?? [];

    this.showProfesorBoard = this.roles.includes('Angular_User');


    this.email = user?.email ?? '';
  }

  this.eventBusSub = this.eventBusService.on('logout', () => {
    this.logout();
  });
}


  logout(): void {
  this.authService.logout();           
  this.storageService.clean();         

  window.location.reload();            
}

}
