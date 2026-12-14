using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExamRequestsController : ControllerBase
    {
        private readonly IExamRequestService _examRequestService;

        public ExamRequestsController(IExamRequestService examRequestService)
        {
            _examRequestService = examRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _examRequestService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _examRequestService.GetByIdAsync(id);
            if (request == null)
                return NotFound($"Cererea cu id-ul {id} nu a fost găsită.");

            return Ok(request);
        }

        [HttpPost]
        [Authorize(Roles = "group_leader")]
        public async Task<IActionResult> Create([FromBody] CreateExamRequestRequest request)
        {
            try
            {
                var created = await _examRequestService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.ExamRequestId }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:int}/review")]
        [Authorize(Roles = "admin,secretariat")]
        public async Task<IActionResult> Review(int id, [FromBody] ReviewExamRequestRequest review)
        {
            try
            {
                var reviewed = await _examRequestService.ReviewAsync(id, review);
                if (reviewed == null)
                    return NotFound($"Cererea cu id-ul {id} nu a fost găsită.");

                return Ok(reviewed);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}