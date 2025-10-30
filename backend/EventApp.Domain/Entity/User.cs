using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Entity
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public List<Event> OrganizedEvents { get; set; } = new List<Event>();
        public List<Participant> AttendingEvents { get; set; } = new List<Participant>();

        private User(string name, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        public static User Create(string name, string email, string passwordHash)
        {
            return new User(name, email, passwordHash);
        }
    }
}
