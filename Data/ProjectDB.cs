using Microsoft.EntityFrameworkCore;
using Venue.Features.V1.Artists;
using Venue.Features.V1.Atendees;
using Venue.Features.V1.Events;

namespace Venue.Data
{
    public class ProjectDB : DbContext
    {
        public ProjectDB(DbContextOptions<ProjectDB> options) : base(options)
        {

        }
        public DbSet<Atendee> Atendees { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Event> Events { get; set; }
        //Registration for atendee to event
        //Venue, organizer data, dates, and list of artists and atendees
        //ArtistToVenue to add artist to venue ID
    }
}
