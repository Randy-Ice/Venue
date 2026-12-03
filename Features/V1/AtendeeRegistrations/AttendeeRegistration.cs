using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Venue.Features.V1.Atendees;
using Venue.Features.V1.Events;

namespace Venue.Features.V1.AtendeeRegistrations
{
    [Index(nameof(AtendeeId))]
    [Index(nameof(EventId))]
    public class AttendeeRegistration
    {
        //not registration itself but link atendee to event
        public Guid Id { get; set; }
        [Required]
        public Guid AtendeeId { get; set; }
        [Required]
        public Guid EventId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        //nav properties
        public Atendee Atendee { get; set; }
        public Event Event { get; set; }
    }
}
