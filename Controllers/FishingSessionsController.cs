using FishingSessionsAPI.Enums;
using FishingSessionsAPI.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FishingSessionsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class FishingSessionsController : ControllerBase
    {

        private readonly IFishingSessionService _fishingSessionService;

        public FishingSessionsController(IFishingSessionService fishingSessionService)
        {
            _fishingSessionService = fishingSessionService;
        }

        [HttpPost]
        public async Task<IActionResult> StartSessionAsync()
        {
            var sessionResult = await _fishingSessionService.StartSessionAsync();

            switch (sessionResult.OutCome)
            {
                case Enums.StartSessionOutcome.Success:
                    return Ok(sessionResult.Session);
                case Enums.StartSessionOutcome.AlreadyActive:
                    return Conflict(sessionResult.ErrorMessage);               
                default:
                    return StatusCode(500, "Unexpected start session outcome");
            }
           
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EndSessionAsync(int id)
        {
            var result = await _fishingSessionService.EndSessionAsync(id);

            switch (result.OutCome)
            {
                case Enums.EndSessionOutcome.Success:
                    return Ok();
                case Enums.EndSessionOutcome.NotFound:
                    return NotFound(result.ErrorMessage);
                case Enums.EndSessionOutcome.AlreadyEnded:
                    return Conflict(result.ErrorMessage);
                default:
                    return StatusCode(500, "Unexpected end session outcome");
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetSessionById(int id)
        {
            var session = await _fishingSessionService.GetSessionByIdAsync(id);
            if (session == null)
            {
                return NotFound();
            }
            return Ok(session);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveSessionsAsync()
        {
            var sessions = await _fishingSessionService.GetActiveSessionsAsync();
            return Ok(sessions);
        }

        [HttpGet("completed")]
        public async Task<IActionResult> GetCompletedSessionsAsync()
        {
            var completedSessions = await _fishingSessionService.GetCompletedSessionsAsync();
            return Ok(completedSessions);
        }
    }
}
