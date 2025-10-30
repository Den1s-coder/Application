using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Application.DTO
{
    public record UpdateEventDto
    {
        public string? Title { get; init; }
        public string? Description { get; init; }
        public DateTime StartAt { get; init; }
        public DateTime EndAt { get; init; }
        public string? Location { get; init; }
        public int? Capacity { get; init; }
    }
}
