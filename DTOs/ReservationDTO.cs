namespace PadelPlatform.DTOs
{
    public class ReservationCreateDTO
    {
        public int CourtId { get; set; }
        public DateTime dateTime { get; set; }
        public int DurationHours { get; set; } = 1;
    }

    public class ReservationResponseDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string NameUser { get; set; } = string.Empty;
        public int CourtId { get; set; }
        public string NameCourt { get; set; } = string.Empty;
        public DateTime dateTime { get; set; }
        public int DurationHours { get; set; } = 1;
        public string Status { get; set; } = "pending";
        public string BlockchainTxHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
