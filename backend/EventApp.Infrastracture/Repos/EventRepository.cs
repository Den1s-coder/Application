using EventApp.Domain.Entity;
using EventApp.Domain.Interfaces.Repos;
using Microsoft.EntityFrameworkCore;

namespace EventApp.Infrastracture.Repos
{
    public class EventRepository : IEventRepository
    {
        private readonly EventDbContext _context;

        public EventRepository(EventDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var eventToDelete = _context.Events.FirstOrDefault(e => e.Id == id);

            if (eventToDelete == null) return;
            
            _context.Events.Remove(eventToDelete);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            return await _context.Events
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Event?> GetByIdAsync(Guid id)
        {
            return await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Event updatedEvent)
        {
            _context.Events.Update(updatedEvent);
            await _context.SaveChangesAsync();
        }

        public async Task JoinEvent(Guid eventId, Guid userId)
        {
            var participant = Participant.Create(eventId, userId);

            _context.Participants.Add(participant);
            await _context.SaveChangesAsync();
        }

        public async Task LeaveEvent(Guid eventId, Guid userId)
        {
            var existingParticipants = await _context.Participants
                .FirstOrDefaultAsync(p => p.EventId == eventId && p.UserId == userId);

            if (existingParticipants == null)
                throw new ArgumentException($"No participants with User:{userId} in Event:{eventId}");

            _context.Participants.Remove(existingParticipants);
            await _context.SaveChangesAsync();
        }
    }
}
