import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Router } from '@angular/router';
import { Bike } from '../../models/bike.model';

@Component({
  selector: 'app-item',
  templateUrl: './item.component.html',
  styleUrls: ['./item.component.scss']
})
export class ItemComponent {
  @Input() bike: Bike = {} as Bike;
  @Input() sourcePage = 'home';
  @Output() addToFavourites: EventEmitter<string> = new EventEmitter<string>();

  constructor(private router: Router) {}

  addBikeToFavourites(value: string) {
    this.addToFavourites.emit(value);
  }

  viewDetails() {
    this.router.navigate(['/details', this.bike.ref], { queryParams: { from: this.sourcePage } });
  }
}
