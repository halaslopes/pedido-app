using GestaoDePedidos.Models;

namespace GestaoDePedidos.Services
{
    public class ProdutoService
    {
        private readonly string _connectionString;
        public ProdutoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            var produtos = new List<Produto>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT * FROM Produtos", conn);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                produtos.Add(new Produto
                {
                    Id = reader.GetInt32("Id"),
                    Sku = reader.GetString("Sku"),
                    Nome = reader.GetString("Nome"),
                    PrecoBase = reader.GetDecimal("PrecoBase"),
                    Ativo = reader.GetBoolean("Ativo"),
                    EstoqueAtual = reader.GetInt32("EstoqueAtual")
                });
            }
            return produtos;
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT * FROM Produtos WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Produto
                {
                    Id = reader.GetInt32("Id"),
                    Sku = reader.GetString("Sku"),
                    Nome = reader.GetString("Nome"),
                    PrecoBase = reader.GetDecimal("PrecoBase"),
                    Ativo = reader.GetBoolean("Ativo"),
                    EstoqueAtual = reader.GetInt32("EstoqueAtual")
                };
            }
            return null;
        }

        public async Task<int> CreateAsync(Produto produto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Produtos (Sku, Nome, PrecoBase, Ativo, EstoqueAtual) " +
                "OUTPUT INSERTED.Id VALUES (@Sku, @Nome, @PrecoBase, @Ativo, @EstoqueAtual)", conn);
            cmd.Parameters.AddWithValue("@Sku", produto.Sku);
            cmd.Parameters.AddWithValue("@Nome", produto.Nome);
            cmd.Parameters.AddWithValue("@PrecoBase", produto.PrecoBase);
            cmd.Parameters.AddWithValue("@Ativo", produto.Ativo);
            cmd.Parameters.AddWithValue("@EstoqueAtual", produto.EstoqueAtual);
            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<bool> UpdateAsync(Produto produto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "UPDATE Produtos SET Sku=@Sku, Nome=@Nome, PrecoBase=@PrecoBase, Ativo=@Ativo, EstoqueAtual=@EstoqueAtual WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", produto.Id);
            cmd.Parameters.AddWithValue("@Sku", produto.Sku);
            cmd.Parameters.AddWithValue("@Nome", produto.Nome);
            cmd.Parameters.AddWithValue("@PrecoBase", produto.PrecoBase);
            cmd.Parameters.AddWithValue("@Ativo", produto.Ativo);
            cmd.Parameters.AddWithValue("@EstoqueAtual", produto.EstoqueAtual);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Produtos WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }

}
