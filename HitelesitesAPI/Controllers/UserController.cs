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
        [HttpPut("ModUser")]
        public async Task<IActionResult> ModUser(int id, [FromBody] User user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("Nem lehet üres adatokkal felhasználót frissíteni.");
                }
                var modUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (modUser == null)
                {
                    return NotFound("Nem létező user.");
                }

                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen frissítve lett.", Object = user });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a felhasználó frissítése során: " + ex.Message, Object = user });
            }
        }
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] int id)
        {
            try
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return NotFound("Nem létező user.");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen törölve lett." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a felhasználó törlése során: " + ex.Message });
            }
        }
        [HttpGet("ById")]
        public async Task<IActionResult> ByID([FromQuery]int id)
        {
            try
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return BadRequest("Nem létező user.");
                }
                return StatusCode(200, user);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a felhasználó lekérése során: " + ex.Message });
            }
        }
    }
    }
