import { FavouritesService } from '../../favourites.service';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Bike } from '../../models/bike.model';

@Component({
  selector: 'app-my-favourites',
  templateUrl: './my-favourites.component.html',
  styleUrls: ['./my-favourites.component.scss']
})
export class MyFavouritesComponent implements OnInit {
  favouriteBikes: Bike[] = [];
  loading = true;
  error = false;

  constructor(
    private favouritesService: FavouritesService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadFavourites();
  }

  loadFavourites(): void {
    this.loading = true;
    this.error = false;
    this.favouritesService.getFavourites().subscribe({
      next: (bikes) => {
        this.favouriteBikes = bikes;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading favourites:', err);
        this.error = true;
        this.loading = false;
      }
    });
  }

  removeFromFavourites(ref: string) {
    this.favouritesService.removeFavourite(ref).subscribe({
      next: () => {
        this.favouriteBikes = this.favouriteBikes.filter(b => b.ref !== ref);
      },
      error: (err) => console.error('Error removing favourite:', err)
    });
  }

  viewDetails(ref: string) {
    this.router.navigate(['/details', ref], { queryParams: { from: 'my-favourites' } });
  }
}
