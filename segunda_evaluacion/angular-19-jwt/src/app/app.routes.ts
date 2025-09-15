import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { ProfileComponent } from './pages/profile/profile.component';
import { BoardUserComponent } from './pages/boards/board-user/board-user.component';
import { BoardAdminComponent } from './pages/boards/board-admin/board-admin.component';
import { RegisterComponent } from './pages/register/register.component';
import { ImportExportComponent } from './pages/import-export/import-export.component';
import { NotFoundComponent } from './pages/not-found-component/not-found.component';
import { UserManagementComponent } from './pages/user-management/user-management.component';

export const routes: Routes = [

  {path: 'register', component: RegisterComponent},
  { path: 'login', component: LoginComponent },
  { path: 'profile', component: ProfileComponent },
  { path: 'user', component: BoardUserComponent },
  { path: 'admin', component: BoardAdminComponent },
  {path: 'usermanagement', component: UserManagementComponent},
  {path: 'import-export', component: ImportExportComponent},
  

  { path: '', redirectTo: 'usermanagement', pathMatch: 'full' },
  { path: '**', component: NotFoundComponent }

];
