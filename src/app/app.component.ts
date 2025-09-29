import { Component } from '@angular/core';
import { FormularioComponent } from './pedidos/formulario/formulario.component';
import { ListaComponent } from './pedidos/lista/lista.component';

@Component({
  selector: 'app-root',
  standalone: true, // <-- necessário se estiver usando standalone
  imports: [FormularioComponent, ListaComponent],
  templateUrl: './app.component.html',
})
export class AppComponent {}
