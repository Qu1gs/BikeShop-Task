import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { FavouritesService } from './favourites.service';

const API_BASE = 'http://localhost:5111/api';
const USER_ID_KEY = 'bikeshop_user_id';

describe('FavouritesService', () => {
  let service: FavouritesService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.removeItem(USER_ID_KEY);

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [FavouritesService]
    });

    service = TestBed.inject(FavouritesService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.removeItem(USER_ID_KEY);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getFavourites() should create and persist a user id when missing', () => {
    spyOn(crypto, 'randomUUID').and.returnValue('123e4567-e89b-12d3-a456-426614174000');

    service.getFavourites().subscribe((bikes) => {
      expect(bikes).toEqual([]);
    });

    const req = httpMock.expectOne(`${API_BASE}/favourites`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('X-User-Id')).toBe('123e4567-e89b-12d3-a456-426614174000');
    expect(localStorage.getItem(USER_ID_KEY)).toBe('123e4567-e89b-12d3-a456-426614174000');
    req.flush([]);
  });

  it('addFavourite() should reuse stored user id', () => {
    localStorage.setItem(USER_ID_KEY, 'existing-user-id');
    const randomSpy = spyOn(crypto, 'randomUUID');

    service.addFavourite('bike-ref-1').subscribe();

    const req = httpMock.expectOne(`${API_BASE}/favourites/bike-ref-1`);
    expect(req.request.method).toBe('POST');
    expect(req.request.headers.get('X-User-Id')).toBe('existing-user-id');
    expect(randomSpy).not.toHaveBeenCalled();
    req.flush({});
  });

  it('removeFavourite() should send DELETE with user header', () => {
    localStorage.setItem(USER_ID_KEY, 'existing-user-id');

    service.removeFavourite('bike-ref-2').subscribe();

    const req = httpMock.expectOne(`${API_BASE}/favourites/bike-ref-2`);
    expect(req.request.method).toBe('DELETE');
    expect(req.request.headers.get('X-User-Id')).toBe('existing-user-id');
    req.flush(null);
  });
});
