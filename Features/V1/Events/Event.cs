using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Venue.Features.V1.Events
{
    [Index(nameof(Name))]
    [Index(nameof(Date))]
    public class Event
    {
        //future, add organizer

        public Guid Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }//prob best to make into 1->many location table in future
        public DateTime Date { get; set; }
        [Required]
        [Precision(6, 2)]//max 9999.99
        public Decimal Price { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }
        public byte MinAge { get; set; }

        //associations
        //public List<EventArtists> Artists { get; set; } = new();
        //public List<EventAtendees> Atendees { get; set; } = new();


    }
}
