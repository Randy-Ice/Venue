using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Venue.Data;
using Venue.Features.V1.Events.DTO;

namespace Venue.Features.V1.Events
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly ProjectDB _db;
        public EventController(ProjectDB db)
        {
            _db = db;
        }

        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var events = await _db.Events
                .AsNoTracking()

                .ToListAsync();
            return Ok(events.Adapt<IEnumerable<GetEventSimpleDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var events = await _db.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
            if (events == null)
            {
                return NotFound();
            }
            return Ok(events.Adapt<GetEventDetailsDTO>());
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateEventDTO dto)
        {
            var events = dto.Adapt<Event>();
            await _db.Events.AddAsync(events);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = events.Id }, events.Adapt<GetEventDetailsDTO>());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] PutEventDTO dto)
        {
            var events = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (events == null)
            {
                return NotFound();
            }
            dto.Adapt(events);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var events = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (events == null)
            {
                return NotFound();
            }
            _db.Events.Remove(events);
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}
