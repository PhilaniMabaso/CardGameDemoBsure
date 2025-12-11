
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GameApiService, GameDto, PlayerDto } from '../services/game-api.service';

@Component({
  selector: 'app-game',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './game.component.html',
  styleUrls: ['./game.component.scss']
})
export class GameComponent {
  current?: GameDto;
  loading=false;
  error?: string;
  history: GameDto[] = [];

  constructor(private api: GameApiService) {}

  newGame(){
    this.loading = true; this.error=undefined;
    this.api.createGame().subscribe({
      next: g => { this.current=g; this.loading=false; },
      error: e => { this.error = e.message ?? 'API error'; this.loading=false; }
    });
  }

 hasTie(p: PlayerDto): boolean {
  if (!this.current) return false;
  const same = this.current.players.filter(p1 => p1.score.handSum === p.score.handSum).length;
  return same > 1 ;
 }

  isWinner(p: PlayerDto): boolean {
     return !!p?.score?.isWinner; 
    }

  loadHistory(){
    this.api.listGames(1,10).subscribe({ next: r => this.history = r.items });
  }
}
