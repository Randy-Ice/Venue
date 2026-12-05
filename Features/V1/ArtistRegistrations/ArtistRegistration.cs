using System.ComponentModel.DataAnnotations;
using Venue.Features.V1.Artists;
using Venue.Features.V1.Events;

namespace Venue.Features.V1.ArtistRegistrations
{
    public class ArtistRegistration
    {
        public Guid Id { get; set; }
        [Required]
        public Guid ArtistId { get; set; }
        [Required]
        public Guid EventId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        //nav properties
        public Artist Artist { get; set; }
        public Event Event { get; set; }
    }
}
