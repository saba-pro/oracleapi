using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OracleApi.Repositories;
using OracleApi.DTOs;

namespace OracleApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // حماية جميع الـ endpoints بـ JWT
    public class ClientsController : ControllerBase
    {
        private readonly ClientRepository _repo;

        public ClientsController(ClientRepository repo)
        {
            _repo = repo;
        }

        // جلب جميع المنشآت (Admin + Internal)
        [HttpGet]
        [Authorize(Policy = "CanReadClients")]
        public async Task<IActionResult> GetAllClients([FromQuery] string db = "Oracle21c")
        {
            try
            {
                var clients = await _repo.GetAllClientsAsync(db);

                var result = clients.Select(c => new ClientPublicDto
                {
                    ClientId = c.Client_Id,
                    Name = c.Name ?? string.Empty,
                    BranchName = c.Branch_Name ?? string.Empty,
                    Address = c.Address ?? string.Empty,
                    Phone = c.Telephon_No1 ?? string.Empty,
                    Email = c.E_Mail ?? string.Empty
                });

                return Ok(result);
            }
            catch
            {
                return StatusCode(500, new { Message = "حدث خطأ أثناء جلب البيانات" });
            }
        }

        // جلب منشأة واحدة (Admin + Internal + Partner)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Internal,Partner")]
        public async Task<IActionResult> GetClient(int id, [FromQuery] string db = "Oracle21c")
        {
            try
            {
                var client = await _repo.GetClientByIdAsync(id, db);
                if (client == null) return NotFound();

                var result = new ClientPublicDto
                {
                    ClientId = client.Client_Id,
                    Name = client.Name ?? string.Empty,
                    BranchName = client.Branch_Name ?? string.Empty,
                    Address = client.Address ?? string.Empty,
                    Phone = client.Telephon_No1 ?? string.Empty,
                    Email = client.E_Mail ?? string.Empty
                };

                return Ok(result);
            }
            catch
            {
                return StatusCode(500, new { Message = "حدث خطأ أثناء جلب البيانات" });
            }
        }

        // البحث بالاسم (Admin + Internal + Partner)
        [HttpGet("search/{name}")]
        [Authorize(Roles = "Admin,Internal,Partner")]
        public async Task<IActionResult> SearchClientsByName(string name, [FromQuery] string db = "Oracle21c")
        {
            try
            {
                var clients = await _repo.SearchByNameAsync(name, db);

                var result = clients.Select(c => new ClientPublicDto
                {
                    ClientId = c.Client_Id,
                    Name = c.Name ?? string.Empty,
                    BranchName = c.Branch_Name ?? string.Empty,
                    Address = c.Address ?? string.Empty,
                    Phone = c.Telephon_No1 ?? string.Empty,
                    Email = c.E_Mail ?? string.Empty
                });

                return Ok(result);
            }
            catch
            {
                return StatusCode(500, new { Message = "حدث خطأ أثناء البحث عن البيانات" });
            }
        }
    }
}
