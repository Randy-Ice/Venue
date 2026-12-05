using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Venue.Data;
using Venue.Features.V1.ArtistRegistrations.DTO;

namespace Venue.Features.V1.ArtistRegistrations
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ArtistRegistrationController : ControllerBase
    {
        private readonly ProjectDB _db;
        public ArtistRegistrationController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var artistRegistrations = await _db.ArtistRegistrations.ToListAsync();
            return Ok(artistRegistrations.Adapt<IEnumerable<GetArtistRegistrationDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var artistRegistration = await _db.ArtistRegistrations.FirstOrDefaultAsync(a => a.Id == id);
            if (artistRegistration == null)
            {
                return NotFound();
            }
            return Ok(artistRegistration.Adapt<GetArtistRegistrationDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateArtistRegistrationDTO dto)
        {
            var artist = await _db.Artists.FirstOrDefaultAsync(a => a.Id == dto.ArtistId);
            var eventEntity = await _db.Events.FirstOrDefaultAsync(e => e.Id == dto.EventId);
            if (artist == null)
            {
                return NotFound("Artist not found.");
            }
            if (eventEntity == null)
            {
                return NotFound("Event not found.");
            }
            var existingRegistration =
                await _db.ArtistRegistrations.AnyAsync(x =>
                x.ArtistId == dto.ArtistId &&
                x.EventId == dto.EventId);
            if (existingRegistration)
            {
                return BadRequest("Artist is already registered for this event.");
            }
            var registration = dto.Adapt<ArtistRegistration>();
            await _db.AddAsync(registration);
            await _db.SaveChangesAsync();
            return Ok("Artist registration created successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var registration = await _db.ArtistRegistrations.FirstOrDefaultAsync(x => x.Id == id);
            if (registration == null)
            {
                return NotFound("Artist registration not found.");
            }
            _db.ArtistRegistrations.Remove(registration);
            await _db.SaveChangesAsync();
            return Ok("Artist registration deleted successfully.");
        }
    }
}
