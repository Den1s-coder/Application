using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEvents()
        {
            return Ok("List of events");
        }

        [HttpGet("{eventId:guid}")]
        public IActionResult GetEventById(Guid eventId)
        {
            return Ok("Event details");
        }

        [HttpPost]
        public IActionResult CreateEvent()
        {
            return Ok("Event created");
        }

        [HttpPut("{eventId:guid}")]
        public IActionResult UpdateEvent(Guid eventId)
        {
            return Ok("Event updated");
        }

        [HttpDelete("{eventId:guid}")]
        public IActionResult DeleteEvent(Guid eventId)
        {
            return Ok("Event deleted");
        }

        [HttpPost("{eventId:guid}/join")]
        public IActionResult JoinEvent(Guid eventId)
        {
            return Ok("Joined event");
        }

        [HttpPost("{eventId:guid}/leave")]
        public IActionResult LeaveEvent(Guid eventId)
        {
            return Ok("Left event");
        }
    }
}
