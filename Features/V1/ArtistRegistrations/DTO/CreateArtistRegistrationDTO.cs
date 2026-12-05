using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.ArtistRegistrations.DTO
{
    public class CreateArtistRegistrationDTO
    {

        [Required]
        public Guid ArtistId { get; set; }
        [Required]
        public Guid EventId { get; set; }
        public string? Notes { get; set; }
    }
}
