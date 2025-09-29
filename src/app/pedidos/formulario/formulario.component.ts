import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PedidoService } from '../pedido.service';

@Component({
  selector: 'app-formulario',
  templateUrl: './formulario.component.html',
})
export class FormularioComponent implements OnInit {
  pedidoForm!: FormGroup;

  constructor(private fb: FormBuilder, private service: PedidoService) {}

  ngOnInit(): void {
    this.pedidoForm = this.fb.group({
      clienteId: ['', Validators.required],
      produtoId: ['', Validators.required],
      quantidade: [1, [Validators.required, Validators.min(1)]],
    });
  }

  submit() {
    if (this.pedidoForm.valid) {
      this.service.criarPedido(this.pedidoForm.value).subscribe({
        next: () => {
          alert('Pedido criado com sucesso!');
          this.pedidoForm.reset({ quantidade: 1 });
        },
        error: (err) => alert('Erro ao criar pedido: ' + err.message),
      });
    }
  }
}
