import { Component, OnInit } from '@angular/core';
import { UserService } from '../../../_auth/user.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { StorageService } from '../../../_auth/storage.service';
@Component({
  selector: 'app-board-user',  
  templateUrl: './board-user.component.html',
  styleUrls: ['./board-user.component.css'],  
  standalone: true,
  imports: [FormsModule, CommonModule]
})
export class BoardUserComponent implements OnInit {
  content?: string;

  constructor( private userService: UserService,
    private storageService: StorageService) {}

  ngOnInit(): void {

      const user = this.storageService.getUser();
    if (user && user.id) {
      const userId = user.id;
    this.userService.getUserById(userId).subscribe({
      next: data => {
        this.content = data;
      },
      error: err => {
        if (err.error) {
          try {
            const res = JSON.parse(err.error);
            this.content = res.message;
          } catch {
            this.content = `Error with status: ${err.status} - ${err.statusText}`;
          }
        } else {
          this.content = `Error with status: ${err.status}`;
        }
      }
    });
  }
}

}