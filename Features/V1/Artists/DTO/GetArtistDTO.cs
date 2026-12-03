namespace Venue.Features.V1.Artists.DTO
{
    public class GetArtistDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Singer { get; set; }
        public string? ColabArtist { get; set; }
        public string Genre { get; set; }
    }
}
