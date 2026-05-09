using APBD_03.Models;
using APBD_03.Data;
using Microsoft.AspNetCore.Mvc;

namespace APBD_03.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = InMemoryDatabase.Rooms.AsQueryable();
        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetRoom(int id)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var rooms = InMemoryDatabase.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, System.StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult CreateRoom(Room room)
    {
        var maxId = InMemoryDatabase.Rooms.Any() ? InMemoryDatabase.Rooms.Max(r => r.Id) : 0;
        room.Id = maxId + 1;
        InMemoryDatabase.Rooms.Add(room);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, Room updatedRoom)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        if (InMemoryDatabase.Reservations.Any(res => res.RoomId == id && res.Date >= DateOnly.FromDateTime(DateTime.Now)))
        {
            return Conflict("Cannot delete room with existing future reservations.");
        }

        InMemoryDatabase.Rooms.Remove(room);
        return NoContent();
    }
}
