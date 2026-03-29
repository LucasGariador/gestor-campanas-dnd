import { Component, OnInit, ChangeDetectorRef} from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PersonajeService } from './personaje.service';
import { Personaje } from './personaje.model';
import { JsonPipe } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, JsonPipe],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  personajes: Personaje[] = [];


  constructor(private personajeService: PersonajeService, private cdr: ChangeDetectorRef) {}


ngOnInit(): void {
    console.log("1. El componente se ha cargado. Llamando al servicio...");

    this.personajeService.getPersonajes().subscribe({
      next: (datos) => {
        console.log("2. ¡Datos recibidos del servidor!", datos);
        this.personajes = datos;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error("2. ERROR en la llamada HTTP:", err);
      }
    });
  }
}