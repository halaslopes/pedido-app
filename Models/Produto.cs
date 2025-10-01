namespace GestaoDePedidos.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }
        public bool Ativo { get; set; }
        public int EstoqueAtual { get; set; }
    }

}
