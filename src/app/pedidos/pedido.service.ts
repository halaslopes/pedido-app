import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class PedidoService {
  private apiUrl = 'http://localhost:5000/api/pedidos'; // ajuste conforme sua API

  constructor(private http: HttpClient) {}

  criarPedido(pedido: any): Observable<any> {
    return this.http.post(this.apiUrl, pedido);
  }

  listarPedidos(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  confirmarPedido(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/confirmar`, {});
  }

  cancelarPedido(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/cancelar`, {});
  }
}
