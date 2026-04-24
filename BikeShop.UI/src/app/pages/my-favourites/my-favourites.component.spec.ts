import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FavouritesService } from '../../favourites.service';
import { MyFavouritesComponent } from './my-favourites.component';
import { of, throwError } from 'rxjs';
import { HttpClientModule } from '@angular/common/http';
import { mockBike, bikesResponse } from 'src/app/bike.service.spec';
import { RouterTestingModule } from '@angular/router/testing';

describe('MyFavouritesComponent', () => {
  let component: MyFavouritesComponent;
  let fixture: ComponentFixture<MyFavouritesComponent>;
  let mockFavouritesService: jasmine.SpyObj<FavouritesService>;

  beforeEach(() => {
    mockFavouritesService = jasmine.createSpyObj('FavouritesService', ['getFavourites', 'addFavourite', 'removeFavourite']);
    mockFavouritesService.getFavourites.and.returnValue(of(bikesResponse));
    mockFavouritesService.removeFavourite.and.returnValue(of(undefined));

    TestBed.configureTestingModule({
      declarations: [MyFavouritesComponent],
      imports: [HttpClientModule, RouterTestingModule],
      providers: [{ provide: FavouritesService, useValue: mockFavouritesService }]
    });

    fixture = TestBed.createComponent(MyFavouritesComponent);
    component = fixture.componentInstance;
  });

  it('should be created', () => {
    expect(component).toBeTruthy();
  });

  it('ngOnInit should load favourites from backend', () => {
    component.ngOnInit();
    expect(mockFavouritesService.getFavourites).toHaveBeenCalled();
    expect(component.favouriteBikes).toEqual(bikesResponse);
    expect(component.loading).toBeFalse();
  });

  it('ngOnInit should set error flag on failure', () => {
    mockFavouritesService.getFavourites.and.returnValue(throwError(() => ({ message: 'Error' })));
    component.ngOnInit();
    expect(component.error).toBeTrue();
    expect(component.loading).toBeFalse();
  });

  it('removeFromFavourites should remove bike from list', () => {
    component.favouriteBikes = [...bikesResponse];
    component.removeFromFavourites(mockBike.ref);
    expect(mockFavouritesService.removeFavourite).toHaveBeenCalledWith(mockBike.ref);
    expect(component.favouriteBikes.find(b => b.ref === mockBike.ref)).toBeUndefined();
  });

  it('removing the same bike twice does not create duplicates', () => {
    component.favouriteBikes = [mockBike, { ...mockBike, ref: 'other-ref' }];
    component.removeFromFavourites(mockBike.ref);
    component.removeFromFavourites(mockBike.ref);
    expect(component.favouriteBikes.length).toBe(1);
    expect(component.favouriteBikes[0].ref).toBe('other-ref');
  });
});
