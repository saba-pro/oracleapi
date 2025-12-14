using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using OracleApi.Models;
using Microsoft.Extensions.Configuration;

namespace OracleApi.Repositories
{
    public class ClientRepository
    {
        private readonly IConfiguration _config;

        public ClientRepository(IConfiguration config)
        {
            _config = config;
        }

        private OracleConnection GetConn(string name)
            => new OracleConnection(_config.GetConnectionString(name));

        public async Task<IEnumerable<ClientView>> GetAllClientsAsync(string source = "Oracle21c")
        {
            using var conn = GetConn(source);
            string sql = @"SELECT * FROM API_USER.CLIENTVIEW WHERE ROWNUM <= 200";
            return await conn.QueryAsync<ClientView>(sql);
        }

        public async Task<ClientView?> GetClientByIdAsync(int id, string source = "Oracle21c")
        {
            using var conn = GetConn(source);
            string sql = @"SELECT * FROM API_USER.CLIENTVIEW WHERE CLIENT_ID = :ID";
            return await conn.QueryFirstOrDefaultAsync<ClientView>(sql, new { ID = id });
        }

        public async Task<IEnumerable<ClientView>> SearchByNameAsync(string name, string source = "Oracle21c")
        {
            using var conn = GetConn(source);
            string sql = @"SELECT * FROM API_USER.CLIENTVIEW 
                           WHERE LOWER(NAME) LIKE LOWER(:NAME)
                           AND ROWNUM <= 100";
            return await conn.QueryAsync<ClientView>(sql, new { NAME = "%" + name + "%" });
        }
    }
}
