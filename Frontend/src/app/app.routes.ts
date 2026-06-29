import { Routes } from '@angular/router';
import { BrowseGames } from './components/browse-games/browse-games';
import { EditGame } from './components/edit-game/edit-game';

// Define application routes
export const routes: Routes = [
  { path: '', component: BrowseGames },           // Home page - shows all games
  { path: 'edit/:id', component: EditGame },      // Edit page - create or update game
  { path: '**', redirectTo: '' }                  // Redirect unknown URLs to home
];
