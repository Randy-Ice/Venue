using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.Atendees
{
    public class Atendee
    {
        public Guid Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }
        public string? Bio { get; set; }
        public string? AtendeePhoto { get; set; }
    }
}
