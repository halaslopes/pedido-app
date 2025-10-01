using System.Data;

namespace GestaoDePedidos.Services
{
    public class PedidoService
    {
        private readonly string _connectionString;
        public PedidoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<(decimal PrecoUnitarioFinal, decimal DescontoTotal)> CalcularPrecoFinalAsync(int produtoId, int qtd)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_CalculaPrecoFinal", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@ProdutoId", produtoId);
            cmd.Parameters.AddWithValue("@Qtd", qtd);
            var precoParam = new SqlParameter("@PrecoUnitarioFinal", SqlDbType.Decimal) { Direction = ParameterDirection.Output, Precision = 18, Scale = 2 };
            var descontoParam = new SqlParameter("@DescontoTotal", SqlDbType.Decimal) { Direction = ParameterDirection.Output, Precision = 18, Scale = 2 };
            cmd.Parameters.Add(precoParam);
            cmd.Parameters.Add(descontoParam);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return ((decimal)precoParam.Value, (decimal)descontoParam.Value);
        }

        public async Task<string> ReservarEstoqueAsync(int pedidoId, int produtoId, int qtd)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_ReservarEstoque", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PedidoId", pedidoId);
            cmd.Parameters.AddWithValue("@ProdutoId", produtoId);
            cmd.Parameters.AddWithValue("@Qtd", qtd);
            var resultadoParam = new SqlParameter("@Resultado", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(resultadoParam);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (string)resultadoParam.Value;
        }

        public async Task<string> ConfirmarPedidoAsync(int pedidoId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_ConfirmarPedido", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PedidoId", pedidoId);
            var resultadoParam = new SqlParameter("@Resultado", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(resultadoParam);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (string)resultadoParam.Value;
        }

        public async Task<string> CancelarPedidoAsync(int pedidoId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_CancelarPedido", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@PedidoId", pedidoId);
            var resultadoParam = new SqlParameter("@Resultado", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(resultadoParam);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (string)resultadoParam.Value;
        }
    }

}
