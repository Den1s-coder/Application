namespace EventApp.Domain.Entity
{
    public class Event
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string Location { get; set; }
        public int? Capacity { get; set; }
        public Visibility Visibility { get; set; }
        public Guid OrganizerId { get; set; }
        public User Organizer { get; set; }
        public List<Participant>? Participants { get; set; } = new List<Participant>();


        private Event(string title,
            string description,
            DateTime startAt,
            DateTime endAt,
            string location,
            int capacity,
            Visibility visibility,
            Guid organaizerId)
        {
            Id = new Guid();
            Title = title;
            Description = description;
            StartAt = startAt;
            EndAt = EndAt;
            Location = location;
            Capacity = capacity;
            Visibility = visibility;
            OrganizerId = organaizerId;
        }

        public static Event Create(string title,
            string description,
            DateTime startAt,
            DateTime endAt,
            string location,
            int capacity,
            Visibility visibility,
            Guid organaizerId)
        {
            return new Event(title, description, startAt, endAt, location, capacity, visibility, organaizerId);
        }
    }
}
