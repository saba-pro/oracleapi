using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace OracleApi.Services
{
    public class OracleService
    {
        private readonly IConfiguration _config;

        public OracleService(IConfiguration config)
        {
            _config = config;
        }

        private IDbConnection GetConnection(string dbName)
        {
            string connString = _config.GetConnectionString(dbName)!;
            return new OracleConnection(connString);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, string db = "Oracle21c")
        {
            using var conn = GetConnection(db);
            return await conn.QueryAsync<T>(sql, param);
        }

        public async Task<T> QueryFirstAsync<T>(string sql, object? param = null, string db = "Oracle21c")
        {
            using var conn = GetConnection(db);
            return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
        }

        public async Task<int> ExecuteAsync(string sql, object? param = null, string db = "Oracle21c")
        {
            using var conn = GetConnection(db);
            return await conn.ExecuteAsync(sql, param);
        }
    }
}
