namespace FishingSessionsAPI.DTO
{
    public class CatchDto
    {
        public int Id { get; set; }
        public int FishingSessionId { get; set; }
        public DateTime CaughtAt { get; set; }
    }
}
