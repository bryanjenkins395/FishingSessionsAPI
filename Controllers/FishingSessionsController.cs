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
        public IActionResult StartSession()
        {
            var sessionResult = _fishingSessionService.StartSession();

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
        public IActionResult EndSession(int id)
        {
            var result = _fishingSessionService.EndSession(id);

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
        public IActionResult GetSessionById(int id)
        {
            var session = _fishingSessionService.GetSessionById(id);
            if (session == null)
            {
                return NotFound();
            }
            return Ok(session);
        }

        [HttpGet("active")]
        public IActionResult GetActiveSessions()
        {
            var sessions = _fishingSessionService.GetActiveSessions();
            return Ok(sessions);
        }

        [HttpGet("completed")]
        public IActionResult GetCompletedSessions()
        {
            var completedSessions = _fishingSessionService.GetCompletedSessions();
            return Ok(completedSessions);
        }
    }
}
