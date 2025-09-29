import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule } from '@angular/common/http';

// IMPORTAR O MÓDULO DE PEDIDOS
import { PedidosModule } from './pedidos/pedidos.module';

@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    HttpClientModule,
    PedidosModule, // <-- ADICIONAR AQUI
  ],
  providers: [],
  bootstrap: [AppComponent],
})
export class AppModule {}
