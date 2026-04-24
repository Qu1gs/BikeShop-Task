import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';

import { ItemComponent } from './item.component';

export const mockBike = {
  "manufacturer": "Carrera",
  "ref": "07e9548b-f35e-4e00-99d7-e49b5fb08907",
  "model": "Karkinos",
  "category": "Mountain Bike",
  "price": "€415.00",
  "colour": "Red",
  "weight": "14kg",
  "imgUrl": "/assets/images/bikes/Carrera-Karkinos-Mountain-Bike.png"
}

describe('ItemComponent', () => {
  let component: ItemComponent;
  let fixture: ComponentFixture<ItemComponent>;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ItemComponent ],
      imports: [RouterTestingModule]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ItemComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    component.bike = mockBike;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should emit a new bike to favourites', () => {
    spyOn(component.addToFavourites, 'emit');
    component.addBikeToFavourites('07e9548b-f35e-4e00-99d7-e49b5fb08907');
    expect(component.addToFavourites.emit).toHaveBeenCalledWith('07e9548b-f35e-4e00-99d7-e49b5fb08907');
  });

  it('viewDetails should navigate with home source by default', () => {
    const navigateSpy = spyOn(router, 'navigate');

    component.viewDetails();

    expect(navigateSpy).toHaveBeenCalledWith(['/details', mockBike.ref], { queryParams: { from: 'home' } });
  });

  it('viewDetails should navigate with provided source page', () => {
    const navigateSpy = spyOn(router, 'navigate');
    component.sourcePage = 'my-favourites';

    component.viewDetails();

    expect(navigateSpy).toHaveBeenCalledWith(['/details', mockBike.ref], { queryParams: { from: 'my-favourites' } });
  });
});