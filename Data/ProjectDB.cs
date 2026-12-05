using Microsoft.EntityFrameworkCore;
using Venue.Features.V1.ArtistRegistrations;
using Venue.Features.V1.Artists;
using Venue.Features.V1.AtendeeRegistrations;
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
        public DbSet<AttendeeRegistration> AttendeeRegistrations { get; set; }
        public DbSet<ArtistRegistration> ArtistRegistrations { get; set; }
    }
}
