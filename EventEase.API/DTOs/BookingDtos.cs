namespace EventEase.API.DTOs
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public DateTime BookedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}