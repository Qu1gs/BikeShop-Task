import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BikeService } from '../../bike.service';
import { FavouritesService } from '../../favourites.service';
import { Bike } from '../../models/bike.model';

@Component({
  selector: 'app-details',
  templateUrl: './details.component.html',
  styleUrls: ['./details.component.scss']
})
export class DetailsComponent implements OnInit {
  bike: Bike | null = null;
  loading = true;
  notFound = false;
  private returnTo = '/home';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private bikeService: BikeService,
    private favouritesService: FavouritesService
  ) {}

  ngOnInit(): void {
    const from = this.route.snapshot.queryParamMap.get('from');
    if (from === 'my-favourites') {
      this.returnTo = '/my-favourites';
    }

    const ref = this.route.snapshot.paramMap.get('ref')!;
    this.bikeService.getByRef(ref).subscribe({
      next: (bike) => {
        this.favouritesService.getFavourites().subscribe({
          next: (favs) => {
            this.bike = { ...bike, inFavourites: favs.some(f => f.ref === ref) };
            this.loading = false;
          },
          error: () => {
            this.bike = bike;
            this.loading = false;
          }
        });
      },
      error: (err) => {
        this.loading = false;
        if (err.status === 404) { this.notFound = true; }
      }
    });
  }

  addToFavourites() {
    if (!this.bike) return;
    this.favouritesService.addFavourite(this.bike.ref).subscribe({
      next: () => { this.bike = { ...this.bike!, inFavourites: true }; },
      error: (err) => {
        if (err.status === 409) { this.bike = { ...this.bike!, inFavourites: true }; }
      }
    });
  }

  goBack() {
    this.router.navigate([this.returnTo]);
  }
}
