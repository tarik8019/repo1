import { Routes } from '@angular/router';
import { ProfileComponent } from './pages/profile/profile.component';

import { PartidasComponent } from './pages/partidas/partidas.component';
import { RankingComponent } from './pages/ranking/ranking.component';
import { NotFoundComponent } from './pages/not-found-component/not-found.component';

export const routes: Routes = [


  { path: 'profile', component: ProfileComponent },
  {path: 'partidas', component: PartidasComponent},
  {path: 'ranking', component: RankingComponent},
  
  //Por defecto, se mostrará la pestaña de "Partidas".
  { path: '', redirectTo: 'partidas', pathMatch: 'full' },
  { path: '**', component: NotFoundComponent }

];
