using System.Threading.Tasks;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using OracleApi.Models;
using Microsoft.Extensions.Configuration;


namespace OracleApi.Repositories
{
    public class UserRepository
    {
        private readonly string _conn;

        public UserRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("Oracle21c")!;
        }

        public async Task<ApiUser?> GetUserAsync(string username)
        {
            using var db = new OracleConnection(_conn);

                       string sql = @"
                SELECT 
                    ID AS Id,
                    USERNAME AS Username,
                    PASSWORD_HASH AS PasswordHash,
                    ROLE AS Role
                FROM API_USER.USERS
                WHERE USERNAME = :USERNAME 
                  AND IS_ACTIVE = 1 
                  AND DELETED_AT IS NULL
            ";

            var user = await db.QueryFirstOrDefaultAsync<ApiUser>(sql, new { USERNAME = username });

            if (user != null)
            {
                Console.WriteLine("DB HASH = " + user.PasswordHash);
            }
            else
            {
                Console.WriteLine("USER NOT FOUND");
            }

            return user;
        }
    }
}


