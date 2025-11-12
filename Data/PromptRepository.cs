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
    }
}