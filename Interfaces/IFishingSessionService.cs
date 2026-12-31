using FishingSessionsAPI.DTO;
using FishingSessionsAPI.Models;
using FishingSessionsAPI.Results;

namespace FishingSessionsAPI.Interfaces
{
    public interface IFishingSessionService
    {
        Task<StartSessionResult> StartSessionAsync();
        Task<EndSessionResult> EndSessionAsync(int id);

        Task<FishingSession?> GetSessionByIdAsync(int id);
        Task<List<FishingSession>> GetActiveSessionsAsync();
        Task<List<FishingSessionDto>> GetCompletedSessionsAsync();
    }
}
