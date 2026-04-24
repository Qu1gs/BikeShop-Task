import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { BikeService } from './bike.service';
import { Bike } from './models/bike.model';

const API_BASE = 'http://localhost:5111/api';

export const mockBike: Bike = {
  ref: '07e9548b-f35e-4e00-99d7-e49b5fb08907',
  manufacturer: 'Carrera',
  model: 'Karkinos',
  category: 'Mountain Bike',
  price: '€415.00',
  colour: 'Red',
  weight: '14kg',
  imgUrl: '/assets/images/bikes/Carrera-Karkinos-Mountain-Bike.png'
};

export const bikesResponse: Bike[] = [mockBike];

describe('BikeService', () => {
  let service: BikeService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [BikeService]
    });
    service = TestBed.inject(BikeService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('list() should GET /api/bikes', () => {
    service.list().subscribe(bikes => {
      expect(bikes).toEqual(bikesResponse);
    });
      const req = httpMock.expectOne('http://localhost:5111/api/bikes');
    expect(req.request.method).toBe('GET');
    req.flush(bikesResponse);
  });

  it('getByRef() should GET /api/bikes/:ref', () => {
    const ref = mockBike.ref;
    service.getByRef(ref).subscribe(bike => {
      expect(bike).toEqual(mockBike);
    });
      const req = httpMock.expectOne(`http://localhost:5111/api/bikes/${ref}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockBike);
  });

  it('create() should POST /api/bikes', () => {
    const request = { manufacturer: 'Trek', model: 'FX3', category: 'Hybrid', price: 799, colour: 'Black', weightKg: 10, imgUrl: '/img.png' };
    service.create(request).subscribe(bike => {
      expect(bike.manufacturer).toBe('Trek');
    });
      const req = httpMock.expectOne('http://localhost:5111/api/bikes');
    expect(req.request.method).toBe('POST');
    req.flush({ ...request, ref: 'new-ref', weight: '10kg', price: 'EUR799.00' });
  });
});
