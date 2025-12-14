using Microsoft.AspNetCore.Mvc;
using OracleApi.Models;
using OracleApi.Services;
using OracleApi.Repositories;
using System.Threading.Tasks;
using BCrypt.Net;

namespace OracleApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserRepository _userRepo;
        private readonly AuthService _authService;

        public AuthController(UserRepository userRepo, AuthService authService)
        {
            _userRepo = userRepo;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new { message = "اسم المستخدم أو كلمة المرور فارغة" });

            var user = await _userRepo.GetUserAsync(req.Username);

            if (user == null)
                return Unauthorized(new { message = "اسم المستخدم غير صحيح" });

            // ✅ فحص كلمة المرور قبل التحقق
            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                return StatusCode(500, new { message = "كلمة المرور للمستخدم غير مخزنة في قاعدة البيانات" });

            bool valid;
            try
            {
                valid = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
            }
            catch
            {
                return StatusCode(500, new { message = "خطأ في التحقق من كلمة المرور (hash غير صالح)" });
            }

            if (!valid)
                return Unauthorized(new { message = "كلمة المرور غير صحيحة" });

            if (string.IsNullOrWhiteSpace(user.Role))
                return Unauthorized(new { message = "المستخدم لا يملك صلاحيات" });

            // إنشاء JWT
            var token = _authService.GenerateJwtToken(user.Username, user.Role);

            return Ok(new
            {
                token = token,
                username = user.Username,
                role = user.Role
            });
        }
    }

    public class LoginDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
