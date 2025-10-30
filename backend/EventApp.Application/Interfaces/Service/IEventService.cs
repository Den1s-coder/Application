using EventApp.Application.DTO;
using EventApp.Domain.Entity;

namespace EventApp.Application.Interfaces.Service
{
    public interface IEventService
    {
        Task CreateEventAsync(CreateEventDto createEventDto);
        Task DeleteEventAsync(Guid id);
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(Guid id);
        Task JoinEvent(Guid eventId, Guid userId);
        Task LeaveEvent(Guid eventId, Guid userId);
        Task UpdateEventAsync(Guid id, UpdateEventDto updatedEvent);
    }
}