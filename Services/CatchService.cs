using FishingSessionsAPI.Data;
using FishingSessionsAPI.Interfaces;
using FishingSessionsAPI.Models;
using FishingSessionsAPI.Results;
using Microsoft.EntityFrameworkCore;

namespace FishingSessionsAPI.Services
{
    public class CatchService : ICatchService
    {
        private readonly FishingDbContext _context;

        public CatchService(FishingDbContext context)
        {
            _context = context;
        }
        public async Task<LogCatchResult> LogCatchAsync(int fishingSessionId, DateTime caughtAt)
        {
            var session = await _context.FishingSessions.FirstOrDefaultAsync(f => f.Id == fishingSessionId);

            if (session == null)
            {
                return new LogCatchResult
                {
                    Outcome = Enums.LogCatchOutcome.SessionNotFound,
                    ErrorMessage = "Fishing session not found"
                };
            }

            if (session.EndTime != null)
            {
                return new LogCatchResult
                {
                    Outcome = Enums.LogCatchOutcome.SessionAlreadyEnded,
                    ErrorMessage = "Cannot log a catch against a completed session"
                };
            }        

            var catchRecord = new Catch
            {
                FishingSessionId = fishingSessionId,
                CaughtAt = caughtAt
            };

            _context.Catches.Add(catchRecord);
            await _context.SaveChangesAsync();

            return new LogCatchResult
            {
                Outcome = Enums.LogCatchOutcome.Success,
                Catch = new DTO.CatchDto
                {
                    Id = catchRecord.Id,
                    FishingSessionId = catchRecord.FishingSessionId,
                    CaughtAt = catchRecord.CaughtAt

                }
            };
        }
    }
}
