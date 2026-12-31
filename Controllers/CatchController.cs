using FishingSessionsAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FishingSessionsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CatchController : ControllerBase
    {
        private readonly ICatchService _catchService;

        public CatchController(ICatchService catchService)
        {
            _catchService = catchService;
        }

        [HttpPost]
        public async Task<IActionResult> LogCatchAsync(int fishingSessionId, DateTime caughtAt)
        {
            var catchResult = await _catchService.LogCatchAsync(fishingSessionId, caughtAt);

            switch (catchResult.Outcome)
            {
                case Enums.LogCatchOutcome.Success:
                    return Ok(catchResult.Catch);
                case Enums.LogCatchOutcome.SessionNotFound:
                    return NotFound(catchResult.ErrorMessage);
                case Enums.LogCatchOutcome.SessionAlreadyEnded:
                    return Conflict(catchResult.ErrorMessage);
                default:
                    return StatusCode(500, "Unexpected catch outcome");
            }

        }


    }
}
