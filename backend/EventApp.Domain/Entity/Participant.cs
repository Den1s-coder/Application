using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Entity
{
    public class Participant
    {
        public Guid EventId { get; set; }
        public Event Event { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        public Participant(Guid eventId, Guid userId)
        {
            EventId = eventId;
            UserId = userId;
        }
    }
}
