using FishingSessionsAPI.Enums;
using FishingSessionsAPI.Models;

namespace FishingSessionsAPI.Results
{
    public class StartSessionResult
    {
        public StartSessionOutcome OutCome { get; set; }
        public string? ErrorMessage { get; set; }
        public FishingSession? Session {  get; set; }
    }
}
