import { Component, OnInit } from '@angular/core';
import { PedidoService } from '../pedido.service';

@Component({
  selector: 'app-lista',
  templateUrl: './lista.component.html',
})
export class ListaComponent implements OnInit {
  pedidos: any[] = [];
  displayedColumns: string[] = ['id', 'clienteId', 'status', 'total', 'acoes'];

  constructor(private service: PedidoService) {}

  ngOnInit(): void {
    this.carregarPedidos();
  }

  carregarPedidos() {
    this.service.listarPedidos().subscribe((res) => (this.pedidos = res));
  }

  confirmar(id: number) {
    this.service.confirmarPedido(id).subscribe(() => this.carregarPedidos());
  }

  cancelar(id: number) {
    this.service.cancelarPedido(id).subscribe(() => this.carregarPedidos());
  }
}
