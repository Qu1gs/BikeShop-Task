import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BikeService } from '../../bike.service';
import { FavouritesService } from '../../favourites.service';
import { HomeComponent } from './home.component';
import { of, throwError } from 'rxjs';
import { ItemComponent } from 'src/app/components/item/item.component';
import { HttpClientModule } from '@angular/common/http';
import { RouterTestingModule } from '@angular/router/testing';
import { mockBike, bikesResponse } from 'src/app/bike.service.spec';
import { Bike } from 'src/app/models/bike.model';

describe('HomeComponent', () => {
  let component: HomeComponent;
  let fixture: ComponentFixture<HomeComponent>;
  let mockBikeService: jasmine.SpyObj<BikeService>;
  let mockFavouritesService: jasmine.SpyObj<FavouritesService>;

  beforeEach(() => {
    mockBikeService = jasmine.createSpyObj('BikeService', ['list']);
    mockFavouritesService = jasmine.createSpyObj('FavouritesService', ['getFavourites', 'addFavourite', 'removeFavourite']);

    mockBikeService.list.and.returnValue(of(bikesResponse));
    mockFavouritesService.getFavourites.and.returnValue(of([]));
    mockFavouritesService.addFavourite.and.returnValue(of({} as Bike));

    TestBed.configureTestingModule({
      declarations: [HomeComponent, ItemComponent],
      imports: [HttpClientModule, RouterTestingModule],
      providers: [
        { provide: BikeService, useValue: mockBikeService },
        { provide: FavouritesService, useValue: mockFavouritesService }
      ]
    });

    fixture = TestBed.createComponent(HomeComponent);
    component = fixture.componentInstance;
  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });

  it('ngOnInit should load bikes from API', () => {
    component.ngOnInit();
    expect(mockBikeService.list).toHaveBeenCalled();
    expect(component.bikes.length).toBe(bikesResponse.length);
  });

  it('ngOnInit should mark bikes already in favourites', () => {
    mockFavouritesService.getFavourites.and.returnValue(of([mockBike]));
    component.ngOnInit();
    const fav = component.bikes.find(b => b.ref === mockBike.ref);
    expect(fav?.inFavourites).toBeTrue();
  });

  it('ngOnInit should handle bike service error gracefully', () => {
    spyOn(console, 'error');
    mockBikeService.list.and.returnValue(throwError(() => ({ message: 'Error' })));
    component.ngOnInit();
    expect(component.bikes).toEqual([]);
  });

  it('ngOnInit should fallback to bikes list when favourites lookup fails', () => {
    mockFavouritesService.getFavourites.and.returnValue(throwError(() => ({ message: 'Favourites error' })));

    component.ngOnInit();

    expect(component.bikes.length).toBe(bikesResponse.length);
    expect(component.bikes.every(b => !b.inFavourites)).toBeTrue();
  });

  it('addBikeToFavourites should call favourites service', () => {
    component.bikes = [...bikesResponse];
    component.addBikeToFavourites(mockBike.ref);
    expect(mockFavouritesService.addFavourite).toHaveBeenCalledWith(mockBike.ref);
  });

  it('addBikeToFavourites marks bike as favourite on success', () => {
    component.bikes = [
      { ...mockBike, inFavourites: false },
      { ...mockBike, ref: 'other-ref', inFavourites: false }
    ];

    component.addBikeToFavourites(mockBike.ref);

    const bike = component.bikes.find(b => b.ref === mockBike.ref);
    const otherBike = component.bikes.find(b => b.ref === 'other-ref');
    expect(bike?.inFavourites).toBeTrue();
    expect(otherBike?.inFavourites).toBeFalse();
  });

  it('addBikeToFavourites marks bike as favourite on 409 conflict', () => {
    component.bikes = [
      { ...mockBike, inFavourites: false },
      { ...mockBike, ref: 'other-ref', inFavourites: false }
    ];
    mockFavouritesService.addFavourite.and.returnValue(throwError(() => ({ status: 409 })));
    component.addBikeToFavourites(mockBike.ref);
    const bike = component.bikes.find(b => b.ref === mockBike.ref);
    const otherBike = component.bikes.find(b => b.ref === 'other-ref');
    expect(bike?.inFavourites).toBeTrue();
    expect(otherBike?.inFavourites).toBeFalse();
  });

  it('addBikeToFavourites logs error on non-409 failure', () => {
    const errorSpy = spyOn(console, 'error');
    component.bikes = [{ ...mockBike, inFavourites: false }];
    mockFavouritesService.addFavourite.and.returnValue(throwError(() => ({ status: 500, message: 'Server error' })));

    component.addBikeToFavourites(mockBike.ref);

    const bike = component.bikes.find(b => b.ref === mockBike.ref);
    expect(bike?.inFavourites).toBeFalse();
    expect(errorSpy).toHaveBeenCalled();
  });
});
