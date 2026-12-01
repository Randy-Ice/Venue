using Microsoft.EntityFrameworkCore;

namespace Venue.Data
{
    public class ProjectDB : DbContext
    {
        public ProjectDB(DbContextOptions<ProjectDB> options) : base(options)
        {

        }
    }
}
