namespace GestaoDePedidos.Models
{
    public enum TipoPromocao { PORCENTAGEM, VALOR, LEVEXPAGUEY }

    public class Promocao
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public TipoPromocao Tipo { get; set; }
        public decimal Param1 { get; set; } // % ou valor do produto
        public int? Param2 { get; set; } // X no "leve X pague Y"
        public int? Param3 { get; set; } // Y no "leve X pague Y"
        public bool Ativo { get; set; }
    }

}
