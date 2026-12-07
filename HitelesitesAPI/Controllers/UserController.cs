using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private HitelesitContext _context;
        public UserController(HitelesitContext context)
        {
            _context = context;
        }
        [HttpPost("NewUser")]
        public async Task<IActionResult> NewUser([FromBody] User user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("Nem lehet üres adatokkal felhasználót létrehozni.");
                }
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A usert sikeresen mentettük " , Object = user });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a felhasználó létrehozása során: " + ex.Message, Object = user });
            }
        }
    }
    }
