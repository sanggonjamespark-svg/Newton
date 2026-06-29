import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { VideoGameService } from '../../services/video-game.service';
import { VideoGame } from '../../models/video-game.model';

@Component({
  selector: 'app-edit-game',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './edit-game.html'
})
export class EditGame implements OnInit {
  // Form object to handle input fields
  gameForm: FormGroup;
  // True if editing existing game, false if creating new
  isEditMode = false;
  // ID of the game being edited
  gameId: number | null = null;
  // Loading flag
  loading = false;
  // Error message
  error: string | null = null;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private videoGameService: VideoGameService
  ) {
    // Create form with validation rules
    this.gameForm = this.fb.group({
      title: ['', Validators.required],
      genre: ['', Validators.required],
      description: ['']
    });
  }

  // Called when component loads
  ngOnInit(): void {
    // Get the ID from the URL
    const id = this.route.snapshot.paramMap.get('id');

    // If ID exists and is not 'new', we're editing
    if (id && id !== 'new') {
      this.isEditMode = true;
      this.gameId = parseInt(id);
      this.loadGame(this.gameId);
    }
  }

  // Load existing game data
  loadGame(id: number): void {
    this.loading = true;
    this.videoGameService.getVideoGame(id).subscribe({
      next: (game) => {
        // Fill form with game data
        this.gameForm.patchValue(game);
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load game';
        this.loading = false;
      }
    });
  }

  // Called when form is submitted
  onSubmit(): void {
    // Check if form is valid
    if (this.gameForm.invalid) {
      return;
    }

    // Create game object from form
    const game: VideoGame = {
      id: this.gameId || 0,
      title: this.gameForm.value.title,
      genre: this.gameForm.value.genre,
      description: this.gameForm.value.description
    };

    // Call update or create based on mode
    if (this.isEditMode && this.gameId) {
      this.updateGame(this.gameId, game);
    } else {
      this.createGame(game);
    }
  }

  // Create new game
  createGame(game: VideoGame): void {
    this.loading = true;
    this.videoGameService.createVideoGame(game).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.error = 'Failed to create game';
        this.loading = false;
      }
    });
  }

  // Update existing game
  updateGame(id: number, game: VideoGame): void {
    this.loading = true;
    this.videoGameService.updateVideoGame(id, game).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.error = 'Failed to update game';
        this.loading = false;
      }
    });
  }

  // Go back to main page
  cancel(): void {
    this.router.navigate(['/']);
  }

  // Check if a field has errors
  isFieldInvalid(fieldName: string): boolean {
    const field = this.gameForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }
}
