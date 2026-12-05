namespace Venue.Features.V1.ArtistRegistrations.DTO
{
    public class GetArtistRegistrationDTO
    {
        public Guid Id { get; set; }

        public Guid ArtistId { get; set; }

        public Guid EventId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string? Notes { get; set; }
    }
}
