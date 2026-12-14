using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAllAsync();
            return Ok(rooms);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null)
                return NotFound($"Sala cu id-ul {id} nu a fost găsită.");

            return Ok(room);
        }

        [HttpPost]
        [Authorize(Roles = "secretariat,admin")]
        public async Task<IActionResult> Create([FromBody] Room room)
        {
            try
            {
                var created = await _roomService.CreateAsync(room);
                return CreatedAtAction(nameof(GetById), new { id = created.ResourceId }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "secretariat,admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Room room)
        {
            if (id != room.ResourceId)
                return BadRequest("Id-ul din URL nu corespunde cu cel din corp.");

            try
            {
                var updated = await _roomService.UpdateAsync(room);
                if (updated == null)
                    return NotFound($"Sala cu id-ul {id} nu a fost găsită.");

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "secretariat,admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _roomService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Sala cu id-ul {id} nu a fost găsită.");

            return NoContent();
        }


        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] RoomSearchQuery query)
        {
            try
            {
                var rooms = await _roomService.SearchAsync(query);
                return Ok(rooms);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
