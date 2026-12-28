using FishingSessionsAPI.Models;

namespace FishingSessionsAPI.DTO
{
    public class FishingSessionDto
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public List<CatchDto> Catches { get; set; } = new();
    }
}
