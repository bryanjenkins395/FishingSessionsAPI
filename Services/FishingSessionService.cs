using FishingSessionsAPI.Data;
using FishingSessionsAPI.Interfaces;
using FishingSessionsAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using FishingSessionsAPI.Results;
using FishingSessionsAPI.Enums;
using Microsoft.EntityFrameworkCore;
using FishingSessionsAPI.DTO;

namespace FishingSessionsAPI.Services
{
    public class FishingSessionService : IFishingSessionService
    {
        private readonly FishingDbContext _context;

        public FishingSessionService(FishingDbContext context)
        {
            _context = context;
        }
        public async Task<StartSessionResult> StartSessionAsync()
        {
            bool hasActiveSession = await _context.FishingSessions.AnyAsync(f => f.EndTime == null);

            if (hasActiveSession)
            {
                return new StartSessionResult
                {
                    ErrorMessage = "There is already an active session",
                    OutCome = StartSessionOutcome.AlreadyActive
                };
            }

            var session = new FishingSession
            {
                StartTime = DateTime.Now,
                EndTime = null
            };

            _context.FishingSessions.Add(session);
            await _context.SaveChangesAsync();

            return  new StartSessionResult
            {                
                OutCome = StartSessionOutcome.Success,
                Session = session
            };
        }

        public async Task<EndSessionResult> EndSessionAsync(int id)
        {
            var session = await GetSessionByIdAsync(id);

            if (session == null)
            {
                return new EndSessionResult
                {
                    OutCome = EndSessionOutcome.NotFound,
                    ErrorMessage = "Fishing session not found"
                };
            }

            if (session.EndTime != null)
            {
                return new EndSessionResult
                {
                    OutCome = EndSessionOutcome.AlreadyEnded,
                    ErrorMessage = "Fishing session has already been ended"
                };
            }

            session.EndTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return new EndSessionResult
            {
                OutCome = EndSessionOutcome.Success
            };
        }

        public async Task<FishingSession?> GetSessionByIdAsync(int id)
        {
            return await _context.FishingSessions.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<FishingSession>> GetActiveSessionsAsync()
        {
            return await _context.FishingSessions.Where(f => f.EndTime == null).ToListAsync();
        }

        public async Task<List<FishingSessionDto>> GetCompletedSessionsAsync()
        {
            return  await _context.FishingSessions
                    .Where(f => f.EndTime != null)
                    .OrderByDescending(f => f.StartTime)
                     .Select(f => new FishingSessionDto
                     {
                         Id = f.Id,
                         StartTime = f.StartTime,
                         EndTime = f.EndTime,
                         Catches = f.Catches.Select(c => new CatchDto
                         {
                             Id = c.Id,
                             FishingSessionId = c.FishingSessionId,
                             CaughtAt = c.CaughtAt
                         }).ToList()
                     })
                    .ToListAsync();

        }
    }
}
