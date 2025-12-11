
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CardDto { rank: string; suit: string; value: number; deckId: number; }
export interface ScoreDto { handSum: number; suitProduct: number; isWinner: boolean; }
export interface PlayerDto { id: string; name: string; seat: number; cards: CardDto[]; score: ScoreDto; }
export interface GameDto { id: string; createdAt: string; players: PlayerDto[]; }

@Injectable({ providedIn: 'root' })
export class GameApiService {
  private API = 'http://localhost:5000/api';
  constructor(private http: HttpClient) {}

  createGame(): Observable<GameDto> { return this.http.post<GameDto>(`${this.API}/games`, {}); }
  getGame(id: string): Observable<GameDto> { return this.http.get<GameDto>(`${this.API}/games/${id}`); }
  listGames(page=1, pageSize=20): Observable<{total:number; page:number; pageSize:number; items:GameDto[]}> {
    return this.http.get<{total:number; page:number; pageSize:number; items:GameDto[]}>(`${this.API}/games`, { params: { page, pageSize } as any });
  }
  redeal(id: string): Observable<GameDto> { return this.http.post<GameDto>(`${this.API}/games/${id}/redeal`, {}); }
}
