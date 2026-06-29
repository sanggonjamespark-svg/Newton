import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { VideoGameService } from '../../services/video-game.service';
import { VideoGame } from '../../models/video-game.model';

@Component({
  selector: 'app-browse-games',
  imports: [CommonModule],
  templateUrl: './browse-games.html'
})
export class BrowseGames implements OnInit {
  // Array to store all games
  videoGames: VideoGame[] = [];
  // Flag to show/hide loading spinner
  loading = false;
  // Error message to display if something goes wrong
  error: string | null = null;

  constructor(
    private videoGameService: VideoGameService,
    private router: Router,
    private cdr: ChangeDetectorRef  // Helps update the view when data changes
  ) {}

  // Called automatically when component loads
  ngOnInit(): void {
    this.loadVideoGames();
  }

  // Get all games from the API
  loadVideoGames(): void {
    this.loading = true;

    this.videoGameService.getVideoGames().subscribe({
      next: (games) => {
        this.videoGames = games;
        this.loading = false;
        this.cdr.detectChanges();  // Tell Angular to update the view
        console.log('Loaded games:', games);
      },
      error: (err) => {
        this.error = 'Failed to load games';
        this.loading = false;
        this.cdr.detectChanges();  // Tell Angular to update the view
        console.error('Error:', err);
      }
    });
  }

  // Navigate to edit page
  editGame(id: number): void {
    this.router.navigate(['/edit', id]);
  }

  // Delete a game
  deleteGame(id: number): void {
    if (confirm('Are you sure you want to delete this game?')) {
      this.videoGameService.deleteVideoGame(id).subscribe({
        next: () => {
          // Reload the list after deleting
          this.loadVideoGames();
        },
        error: (err) => {
          this.error = 'Failed to delete game';
        }
      });
    }
  }

  // Navigate to create new game page
  createNewGame(): void {
    this.router.navigate(['/edit', 'new']);
  }
}
