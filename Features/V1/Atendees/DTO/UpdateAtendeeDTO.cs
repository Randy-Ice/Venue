using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.Atendees.DTO
{
    public class UpdateAtendeeDTO
    {
        [Required]

        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }

    }
}
