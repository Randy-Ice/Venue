namespace Venue.Features.V1.Atendees.DTO
{
    public class GetAtendeeDTO
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

    }
}
