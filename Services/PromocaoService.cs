using GestaoDePedidos.Models;

namespace GestaoDePedidos.Services
{
    public class PromocaoService
    {
        private readonly string _connectionString;
        public PromocaoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Promocao>> GetAllAsync()
        {
            var list = new List<Promocao>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT * FROM Promocoes", conn);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Promocao
                {
                    Id = reader.GetInt32("Id"),
                    ProdutoId = reader.GetInt32("ProdutoId"),
                    Tipo = Enum.Parse<TipoPromocao>(reader.GetString("Tipo")),
                    Param1 = reader.GetDecimal("Param1"),
                    Param2 = reader.IsDBNull("Param2") ? null : reader.GetInt32("Param2"),
                    Param3 = reader.IsDBNull("Param3") ? null : reader.GetInt32("Param3"),
                    Ativo = reader.GetBoolean("Ativo")
                });
            }
            return list;
        }

        public async Task<Promocao?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT * FROM Promocoes WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Promocao
                {
                    Id = reader.GetInt32("Id"),
                    ProdutoId = reader.GetInt32("ProdutoId"),
                    Tipo = Enum.Parse<TipoPromocao>(reader.GetString("Tipo")),
                    Param1 = reader.GetDecimal("Param1"),
                    Param2 = reader.IsDBNull("Param2") ? null : reader.GetInt32("Param2"),
                    Param3 = reader.IsDBNull("Param3") ? null : reader.GetInt32("Param3"),
                    Ativo = reader.GetBoolean("Ativo")
                };
            }
            return null;
        }

        public async Task<int> CreateAsync(Promocao promo)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Promocoes (ProdutoId, Tipo, Param1, Param2, Param3, Ativo) " +
                "OUTPUT INSERTED.Id VALUES (@ProdutoId, @Tipo, @Param1, @Param2, @Param3, @Ativo)", conn);
            cmd.Parameters.AddWithValue("@ProdutoId", promo.ProdutoId);
            cmd.Parameters.AddWithValue("@Tipo", promo.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Param1", promo.Param1);
            cmd.Parameters.AddWithValue("@Param2", promo.Param2.HasValue ? (object)promo.Param2.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Param3", promo.Param3.HasValue ? (object)promo.Param3.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Ativo", promo.Ativo);
            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<bool> UpdateAsync(Promocao promo)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "UPDATE Promocoes SET ProdutoId=@ProdutoId, Tipo=@Tipo, Param1=@Param1, Param2=@Param2, Param3=@Param3, Ativo=@Ativo WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", promo.Id);
            cmd.Parameters.AddWithValue("@ProdutoId", promo.ProdutoId);
            cmd.Parameters.AddWithValue("@Tipo", promo.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Param1", promo.Param1);
            cmd.Parameters.AddWithValue("@Param2", promo.Param2.HasValue ? (object)promo.Param2.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Param3", promo.Param3.HasValue ? (object)promo.Param3.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Ativo", promo.Ativo);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Promocoes WHERE Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }

}
