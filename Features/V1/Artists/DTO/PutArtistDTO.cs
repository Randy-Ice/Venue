using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.Artists.DTO
{
    public class PutArtistDTO
    {
        [Required]

        public string Singer { get; set; }
        public string? ColabArtist { get; set; }

    }
}
