namespace EventEase.API.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        public bool IsPublished { get; set; } = false;
        public int OrganiserId { get; set; }
        public User? Organiser { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
