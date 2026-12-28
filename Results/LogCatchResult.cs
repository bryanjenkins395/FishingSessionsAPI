using FishingSessionsAPI.DTO;
using FishingSessionsAPI.Enums;
using FishingSessionsAPI.Models;

namespace FishingSessionsAPI.Results
{
    public class LogCatchResult
    {
        public LogCatchOutcome Outcome { get; set; }
        public string? ErrorMessage { get; set; }
        public CatchDto? Catch { get; set; }
    }
}
