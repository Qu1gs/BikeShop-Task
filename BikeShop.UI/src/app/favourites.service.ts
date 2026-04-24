import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Bike } from './models/bike.model';

const API_BASE = 'http://localhost:5111/api';
const USER_ID_KEY = 'bikeshop_user_id';

@Injectable({
  providedIn: 'root'
})
export class FavouritesService {

  constructor(private http: HttpClient) { }

  private getUserId(): string {
    let userId = localStorage.getItem(USER_ID_KEY);
    if (!userId) {
      userId = crypto.randomUUID();
      localStorage.setItem(USER_ID_KEY, userId);
    }
    return userId;
  }

  private headers(): HttpHeaders {
    return new HttpHeaders({ 'X-User-Id': this.getUserId() });
  }

  getFavourites(): Observable<Bike[]> {
    return this.http.get<Bike[]>(`${API_BASE}/favourites`, { headers: this.headers() });
  }

  addFavourite(bikeRef: string): Observable<Bike> {
    return this.http.post<Bike>(`${API_BASE}/favourites/${bikeRef}`, null, { headers: this.headers() });
  }

  removeFavourite(bikeRef: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE}/favourites/${bikeRef}`, { headers: this.headers() });
  }
}
