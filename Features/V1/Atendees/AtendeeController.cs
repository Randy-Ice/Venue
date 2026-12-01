using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Venue.Data;
using Venue.Features.V1.Atendees.DTO;

namespace Venue.Features.V1.Atendees
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AtendeeController : ControllerBase
    {
        private readonly ProjectDB _db;
        public AtendeeController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet]
        [EnableQuery]
        //[Authorize(Roles ="Admin")]
        public async Task<IActionResult> Get()
        {
            var atendees = await _db.Atendees
                .AsNoTracking()
                .ToListAsync();
            return Ok(atendees.Adapt<IEnumerable<GetAtendeeDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var atendee = await _db.Atendees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (atendee == null)
            {
                return NotFound();
            }
            return Ok(atendee.Adapt<GetAtendeeDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateAtendeeDTO dto)
        {
            var atendee = dto.Adapt<Atendee>();
            await _db.AddAsync(atendee);
            await _db.SaveChangesAsync();
            var results = atendee.Adapt<GetAtendeeDTO>();
            return CreatedAtAction(nameof(GetById), new { id = atendee.Id }, results);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdateAtendeeDTO dto)
        {
            var atendee = await _db.Atendees.FirstOrDefaultAsync(x => x.Id == id);
            if (atendee == null)
            {
                return NotFound();
            }
            dto.Adapt(atendee);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var atendee = await _db.Atendees.FirstOrDefaultAsync(x => x.Id == id);
            if (atendee == null)
            {
                return NotFound();
            }
            _db.Remove(atendee);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
