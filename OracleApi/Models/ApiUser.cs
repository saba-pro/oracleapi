namespace OracleApi.Models
{
    public class ApiUser
    {
        public required int Id { get; set; } = 0;
        public required string Username { get; set; } = null!;
        public required string PasswordHash { get; set; } = null!;
        public required string Role { get; set; } = null!;
    }
}
