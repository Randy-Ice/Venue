using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.AtendeeRegistrations.DTO
{
    public class CreateAtendeeRegistrationDTO
    {
        [Required]
        public Guid AtendeeId { get; set; }
        [Required]
        public Guid EventId { get; set; }

    }
}
