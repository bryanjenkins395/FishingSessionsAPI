using FishingSessionsAPI.Models;
using FishingSessionsAPI.Results;

namespace FishingSessionsAPI.Interfaces
{
    public interface ICatchService
    {
        LogCatchResult LogCatch(int fishingSessionId, DateTime caughtAt);
    }
}
