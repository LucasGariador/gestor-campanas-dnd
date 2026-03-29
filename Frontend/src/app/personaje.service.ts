import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Personaje } from './personaje.model';

@Injectable({
  providedIn: 'root'
})
export class PersonajeService {
  private apiUrl = 'http://localhost:5294/api/Personaje'; 

  constructor(private http: HttpClient) { }

  getPersonajes(): Observable<Personaje[]> {
    return this.http.get<Personaje[]>(this.apiUrl);
  }
}