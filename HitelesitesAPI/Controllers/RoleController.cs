using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private HitelesitContext _context;
        public RoleController(HitelesitContext context)
        {
            _context = context;
        }
        [HttpPost("NewRole")]
        public async Task<IActionResult> NewRole([FromBody] Role role)
        {
            try
            {
                if (role == null)
                {
                    return BadRequest("Nem lehet üres adatokkal szerepet létrehozni.");
                }
                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerepet sikeresen mentettük.", Object = role });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a szerep létrehozása során: " + ex.Message, Object = role });
            }
        }
        [HttpPut("ModRole")]
        public async Task<IActionResult> ModRole(int id, [FromBody] Role role)
        {
            try
            {
                if (role == null)
                {
                    return BadRequest("Nem lehet üres adatokkal szerepet frissíteni.");
                }
                var modRole = await _context.Roles.FindAsync(id);
                if (modRole == null)
                {
                    return NotFound("Nem létező szerep.");
                }
                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerep sikeresen frissítve lett.", Object = role });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a szerep frissítése során: " + ex.Message, Object = role });
            }
        }
        [HttpDelete("DeleteRole")]
        public async Task<IActionResult> DeleteRole([FromQuery] int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                {
                    return NotFound("Nem létező szerep.");
                }

                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerep sikeresen törölve lett." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a szerep törlése során: " + ex.Message });
            }
        }
        [HttpGet("ById")]
        public async Task<IActionResult> ById([FromQuery] int id)
        {
            try
            {
                var role = await _context.Roles.FindAsync(id);
                if (role == null)
                {
                    return NotFound("Nem létező szerep.");
                }
                return StatusCode(200, role);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = "Hiba a szerep lekérése során: " + ex.Message });
            }
        }

    }
}
