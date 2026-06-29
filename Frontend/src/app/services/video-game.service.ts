import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { VideoGame } from '../models/video-game.model';

@Injectable({
  providedIn: 'root'
})
export class VideoGameService {
  private apiUrl = 'http://localhost:5043/api/videogames';

  constructor(private http: HttpClient) { }

  // Get all games
  getVideoGames(): Observable<VideoGame[]> {
    return this.http.get<VideoGame[]>(this.apiUrl);
  }

  // Get game by ID
  getVideoGame(id: number): Observable<VideoGame> {
    return this.http.get<VideoGame>(`${this.apiUrl}/${id}`);
  }

  // Create new game
  createVideoGame(game: VideoGame): Observable<VideoGame> {
    return this.http.post<VideoGame>(this.apiUrl, game);
  }

  // Update game by ID
  updateVideoGame(id: number, game: VideoGame): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, game);
  }

  // Delete game by ID
  deleteVideoGame(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
