using FishingSessionsAPI.DTO;
using FishingSessionsAPI.Models;
using FishingSessionsAPI.Results;

namespace FishingSessionsAPI.Interfaces
{
    public interface IFishingSessionService
    {
        StartSessionResult StartSession();
        EndSessionResult EndSession(int id);

        FishingSession? GetSessionById(int id);
        List<FishingSession> GetActiveSessions();
        List<FishingSessionDto> GetCompletedSessions();
    }
}
