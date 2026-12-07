using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]

    [ApiController]
    public class BefizetesController : ControllerBase
    {
        public HitelesitContext _context;
        public BefizetesController(HitelesitContext context)
        {
            _context = context;
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var befizetesek = await _context.Befizetes.AsNoTracking().ToListAsync();
                return Ok(befizetesek);
            }
            catch (Exception ex)
            {
                return BadRequest("Hiba a művelet közben" + ex.Message);
            }
        }
    }
}
