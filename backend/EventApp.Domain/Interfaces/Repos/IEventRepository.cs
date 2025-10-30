using EventApp.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Interfaces.Repos
{
    public interface IEventRepository: IGenerycRepository<Event>
    {
        public Task JoinEvent(Guid eventId, Guid userId);
        public Task LeaveEvent(Guid eventId, Guid userId);
    }
}
