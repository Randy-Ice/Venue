using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.Artists
{
    public class Artist
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Singer { get; set; }
        public string? ColabArtist { get; set; }
        public string Genre { get; set; }


    }
}
