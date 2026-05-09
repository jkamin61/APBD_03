using APBD_03.Models;
using APBD_03.Data;
using Microsoft.AspNetCore.Mvc;

namespace APBD_03.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = InMemoryDatabase.Reservations.AsQueryable();
        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, System.StringComparison.OrdinalIgnoreCase));
        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = InMemoryDatabase.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation(Reservation reservation)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound("Room not found.");
        
        if (!room.IsActive)
            return BadRequest("Room is not active.");

        var overlapping = InMemoryDatabase.Reservations.Any(r => 
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime && r.EndTime > reservation.StartTime);

        if (overlapping)
            return Conflict("Reservation overlaps with an existing reservation.");

        var maxId = InMemoryDatabase.Reservations.Any() ? InMemoryDatabase.Reservations.Max(r => r.Id) : 0;
        reservation.Id = maxId + 1;
        InMemoryDatabase.Reservations.Add(reservation);
        
        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, Reservation updatedReservation)
    {
        var reservation = InMemoryDatabase.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
            return NotFound("Room not found.");
        
        if (!room.IsActive)
            return BadRequest("Room is not active.");

        var overlapping = InMemoryDatabase.Reservations.Any(r => 
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            r.StartTime < updatedReservation.EndTime && r.EndTime > updatedReservation.StartTime);

        if (overlapping)
            return Conflict("Reservation overlaps with an existing reservation.");

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = InMemoryDatabase.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        InMemoryDatabase.Reservations.Remove(reservation);
        return NoContent();
    }
}
