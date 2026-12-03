using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Venue.Data;
using Venue.Features.V1.Artists.DTO;

namespace Venue.Features.V1.Artists
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistController : ControllerBase
    {
        private readonly ProjectDB _db;
        public ArtistController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var artists = await _db.Artists
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();
            return Ok(artists.Adapt<IEnumerable<GetArtistDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var artist = await _db.Artists
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (artist == null)
            {
                return NotFound();
            }
            return Ok(artist.Adapt<GetArtistDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateArtist dto)
        {
            var artist = dto.Adapt<Artist>();
            await _db.AddAsync(artist);
            await _db.SaveChangesAsync();
            var results = artist.Adapt<GetArtistDTO>();
            return CreatedAtAction(nameof(GetById), new { id = artist.Id }, results);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, PutArtistDTO dto)
        {
            var artist = await _db.Artists
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (artist == null)
            {
                return NotFound();
            }
            dto.Adapt(artist);
            _db.Artists.Update(artist);
            await _db.SaveChangesAsync();
            return Ok(artist.Adapt<GetArtistDTO>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var artist = await _db.Artists.FirstOrDefaultAsync(x => x.Id == id);
            if (artist == null)
            {
                return NotFound();
            }
            _db.Artists.Remove(artist);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
