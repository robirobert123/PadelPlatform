namespace PadelPlatform.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; }
        public DateTime dateTime { get; set; }
        public int DurationHours { get; set; } = 1;
        public string Status { get; set; } = "pending";
        public string? BlockchainTxHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
