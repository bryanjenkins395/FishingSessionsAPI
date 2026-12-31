using FishingSessionsAPI.Models;
using FishingSessionsAPI.Results;

namespace FishingSessionsAPI.Interfaces
{
    public interface ICatchService
    {
        Task<LogCatchResult> LogCatchAsync(int fishingSessionId, DateTime caughtAt);
    }
}
