using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ReservationQuery query)
        {
            try
            {
                return Ok(await _reservationService.SearchAsync(query));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _reservationService.GetByIdAsync(id);
            if (reservation == null)
                return NotFound($"Rezervarea cu id-ul {id} nu a fost găsită.");

            return Ok(reservation);
        }

        [HttpPost]
        [Authorize(Roles = "admin,teacher,secretariat")]
        public async Task<IActionResult> Create([FromBody] CreateReservationRequest request)
        {
            try
            {
                var created = await _reservationService.CreateDirectAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.ReservationId }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:int}/cancel")]
        [Authorize(Roles = "admin,teacher,secretariat")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var cancelled = await _reservationService.CancelAsync(id);
                if (!cancelled)
                    return NotFound($"Rezervarea cu id-ul {id} nu a fost găsită.");

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}