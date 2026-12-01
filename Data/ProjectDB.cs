using Microsoft.EntityFrameworkCore;
using Venue.Features.V1.Atendees;

namespace Venue.Data
{
    public class ProjectDB : DbContext
    {
        public ProjectDB(DbContextOptions<ProjectDB> options) : base(options)
        {

        }
        public DbSet<Atendee> Atendees { get; set; }
    }
}
