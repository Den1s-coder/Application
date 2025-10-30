using EventApp.Application.DTO;
using EventApp.Application.Interfaces.Service;
using EventApp.Domain.Entity;
using EventApp.Domain.Interfaces.Repos;

namespace EventApp.Application.Service
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;

        public EventService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _eventRepository.GetAllAsync();
        }

        public async Task<Event?> GetEventByIdAsync(Guid id)
        {
            return await _eventRepository.GetByIdAsync(id);
        }

        public async Task CreateEventAsync(CreateEventDto createEventDto)
        {
            var createdEvent = Event.Create(
                createEventDto.Title,
                createEventDto.Description,
                createEventDto.StartAt,
                createEventDto.EndAt,
                createEventDto.Location,
                createEventDto.Capacity,
                createEventDto.Visibility,
                createEventDto.OrganaizerId
            );

            await _eventRepository.CreateAsync(createdEvent);
        }

        public async Task UpdateEventAsync(Guid id, UpdateEventDto updatedEvent)
        {
            var existingEvent = await _eventRepository.GetByIdAsync(id);

            if (existingEvent == null)
                throw new ArgumentException("Event not found");

            existingEvent.Title = updatedEvent.Title;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.StartAt = updatedEvent.StartAt;
            existingEvent.EndAt = updatedEvent.EndAt;
            existingEvent.Location = updatedEvent.Location;
            existingEvent.Capacity = updatedEvent.Capacity;

            await _eventRepository.UpdateAsync(existingEvent);
        }

        public async Task DeleteEventAsync(Guid id)
        {
            await _eventRepository.DeleteAsync(id);
        }

        public async Task JoinEvent(Guid eventId, Guid userId)
        {
            var existingEvent = await _eventRepository.GetByIdAsync(eventId);

            if (existingEvent == null)
                throw new ArgumentException("Event not found");

            await _eventRepository.JoinEvent(eventId, userId);
        }

        public async Task LeaveEvent(Guid eventId, Guid userId)
        {
            var existingEvent = await _eventRepository.GetByIdAsync(eventId);

            if (existingEvent == null)
                throw new ArgumentException("Event not found");

            await _eventRepository.LeaveEvent(eventId, userId);
        }
    }
}
