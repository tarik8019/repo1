import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../_services/ApiService';

@Component({
  selector: 'app-ranking',
  imports: [CommonModule],
  templateUrl: './ranking.component.html',
  styleUrl: './ranking.component.css',
  standalone:true
})
export class RankingComponent implements OnInit {
  ranking: any[] = [];

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.apiService.getPartidas().subscribe(data => {
      this.ranking = data
        .filter(p => !!p.resultado)
        .sort((a, b) => b.resultado - a.resultado)
        .slice(0, 10);
    });
  }
}
