using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;
using System.Text;

namespace Sis_Gest_Sali_Echip_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpPost("import")]
        [Authorize(Roles = "secretariat,admin")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            try
            {
                var result = await _scheduleService.ImportAsync(file);

                // Cu erori, răspunsul conține lista erorilor pe linii
                if (result.Errors.Count > 0)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ics/teacher/{userId:int}")]
        public async Task<IActionResult> TeacherCalendar(int userId, [FromQuery] string semester)
        {
            try
            {
                var ics = await _scheduleService.ExportTeacherCalendarAsync(userId, semester);
                if (ics == null)
                    return NotFound($"Profesorul cu id-ul {userId} nu a fost găsit.");

                return File(Encoding.UTF8.GetBytes(ics), "text/calendar", $"orar-profesor-{userId}.ics");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ics/room/{roomId:int}")]
        public async Task<IActionResult> RoomCalendar(int roomId, [FromQuery] string semester)
        {
            try
            {
                var ics = await _scheduleService.ExportRoomCalendarAsync(roomId, semester);
                if (ics == null)
                    return NotFound($"Sala cu id-ul {roomId} nu a fost găsită.");

                return File(Encoding.UTF8.GetBytes(ics), "text/calendar", $"orar-sala-{roomId}.ics");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}