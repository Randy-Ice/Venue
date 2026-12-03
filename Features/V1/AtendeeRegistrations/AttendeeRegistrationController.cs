using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Venue.Data;
using Venue.Features.V1.AtendeeRegistrations.DTO;

namespace Venue.Features.V1.AtendeeRegistrations
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendeeRegistrationController : ControllerBase
    {
        private readonly ProjectDB _db;
        public AttendeeRegistrationController(ProjectDB db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttendeeRegistration(CreateAtendeeRegistrationDTO dto)
        {
            var atendee_id = await _db.Atendees.FirstOrDefaultAsync(a => a.Id == dto.AtendeeId);
            var event_id = await _db.Events.FirstOrDefaultAsync(e => e.Id == dto.EventId);
            if (atendee_id == null)
            {
                return NotFound("Atendee not found.");
            }
            if (event_id == null)
            {
                return NotFound("Event not found.");
            }

            var existingRegistration =
                await _db.AttendeeRegistrations.AnyAsync(x =>
                x.AtendeeId == dto.AtendeeId &&
                x.EventId == dto.EventId);

            if (existingRegistration)
            {
                return BadRequest("Attendee is already registered for this event.");
            }

            if (event_id.AvailableSlots <= 0)
            {
                return BadRequest("Event is full. No available slots.");
            }
            if (atendee_id.DateOfBirth.AddYears(event_id.MinAge) > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return BadRequest($"Atendee does not meet the minimum age requirement of {event_id.MinAge} years for this event.");
            }
            var registration = dto.Adapt<AttendeeRegistration>();
            event_id.AvailableSlots--;
            await _db.AddAsync(registration);
            await _db.SaveChangesAsync();
            return Ok("Attendee registration created successfully.");

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendeeRegistration(Guid id)
        {
            var registration = await _db.AttendeeRegistrations.FirstOrDefaultAsync(x => x.Id == id);
            if (registration == null)
            {
                return NotFound("Attendee registration not found.");
            }



            var eventEntity = await _db.Events.FirstOrDefaultAsync(e => e.Id == registration.EventId);
            if (eventEntity != null)
            {
                eventEntity.AvailableSlots++;
            }


            _db.AttendeeRegistrations.Remove(registration);
            await _db.SaveChangesAsync();
            return Ok("Attendee registration deleted successfully.");
        }
    }
}
