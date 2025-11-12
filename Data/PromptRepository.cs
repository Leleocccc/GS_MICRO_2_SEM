using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Dapper;
using GS_Micro.Models;

namespace GS_Micro.Data
{
    public class PromptRepository
    {
        private readonly string _connectionString;

        public PromptRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<Prompt> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Prompt>("SELECT * FROM Prompts");
        }

        public Prompt GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<Prompt>("SELECT * FROM Prompts WHERE Id = @Id", new { Id = id });
        }

        public void Add(Prompt prompt)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("INSERT INTO Prompts (Texto, Versao, DataCriacao) VALUES (@Texto, @Versao, @DataCriacao)", prompt);
        }

        public void Update(Prompt prompt)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("UPDATE Prompts SET Texto = @Texto, Versao = @Versao WHERE Id = @Id", prompt);
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("DELETE FROM Prompts WHERE Id = @Id", new { Id = id });
        }
    }
}