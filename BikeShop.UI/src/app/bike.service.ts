import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Bike, CreateBikeRequest } from './models/bike.model';

const API_BASE = 'http://localhost:5111/api';

@Injectable({
  providedIn: 'root'
})
export class BikeService {

  constructor(private http: HttpClient) { }

  list(): Observable<Bike[]> {
    return this.http.get<Bike[]>(`${API_BASE}/bikes`);
  }

  getByRef(ref: string): Observable<Bike> {
    return this.http.get<Bike>(`${API_BASE}/bikes/${ref}`);
  }

  create(request: CreateBikeRequest): Observable<Bike> {
    return this.http.post<Bike>(`${API_BASE}/bikes`, request);
  }
}
