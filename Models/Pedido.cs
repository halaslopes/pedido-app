namespace GestaoDePedidos.Models
{
    public enum StatusPedido { Rascunho, Confirmado, Cancelado, Faturado }

    public class Pedido
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public int ClienteId { get; set; }
        public StatusPedido Status { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalLiquido { get; set; }
        public DateTime CriadoEm { get; set; }

        public List<PedidoItem> Itens { get; set; } = new();
    }

    public class PedidoItem
    {
        public int ProdutoId { get; set; }
        public int Qtd { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal DescontoItem { get; set; }
        public decimal TotalItem { get; set; }
    }

}
