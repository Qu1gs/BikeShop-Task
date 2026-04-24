import { Component, OnInit } from '@angular/core';
import { BikeService } from '../../bike.service';
import { FavouritesService } from '../../favourites.service';
import { Bike } from '../../models/bike.model';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  bikes: Bike[] = [];

  constructor(
    private bikeService: BikeService,
    private favouritesService: FavouritesService
  ) { }

  ngOnInit(): void {
    this.bikeService.list().subscribe({
      next: (bikes) => {
        this.favouritesService.getFavourites().subscribe({
          next: (favs) => {
            const favRefs = new Set(favs.map(f => f.ref));
            this.bikes = bikes.map(b => ({ ...b, inFavourites: favRefs.has(b.ref) }));
          },
          error: () => { this.bikes = bikes; }
        });
      },
      error: (error) => console.error('Error loading bikes:', error)
    });
  }

  addBikeToFavourites(ref: string) {
    this.favouritesService.addFavourite(ref).subscribe({
      next: () => {
        this.bikes = this.bikes.map(b => b.ref === ref ? { ...b, inFavourites: true } : b);
      },
      error: (err) => {
        if (err.status === 409) {
          // Already a favourite - sync state
          this.bikes = this.bikes.map(b => b.ref === ref ? { ...b, inFavourites: true } : b);
        } else {
          console.error('Error adding favourite:', err);
        }
      }
    });
  }
}
