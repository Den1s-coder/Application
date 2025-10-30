namespace EventApp.Domain.Entity
{
    public class Event
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartAt { get; set; }
        public string Location { get; set; }
        public int? Capacity { get; set; }
        public Visibility Visibility { get; set; }
        public Guid OrganizerId { get; set; }
        public List<Participant>? Participants { get; set; } = new List<Participant>();


        public Event(string name, string description, DateTime dateTime, string location, int capacity, Visibility visibility, Guid organaizerId)
        {
            Id = new Guid();
            Name = name;
            Description = description;
            StartAt = dateTime;
            Location = location;
            Capacity = capacity;
            Visibility = visibility;
            OrganizerId = organaizerId;
        }
    }
}
