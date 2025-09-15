import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { StorageService } from './_auth/storage.service';
import { AuthService } from './_auth/auth.service';
import { EventBusService } from './_shared/event-bus.service';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
  imports: [RouterOutlet],
    standalone : true
})
export class AppComponent {
  private roles: string[] = [];
  isLoggedIn = false;
  showProfesorBoard = false;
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

    this.showProfesorBoard = this.roles.includes('profesor');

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
