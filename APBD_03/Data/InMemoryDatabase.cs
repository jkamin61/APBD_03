using APBD_03.Models;

namespace APBD_03.Data;

public static class InMemoryDatabase
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 102", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Lec 201", BuildingCode = "B", Floor = 2, Capacity = 100, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Meet 301", BuildingCode = "C", Floor = 3, Capacity = 10, HasProjector = false, IsActive = false },
        new Room { Id = 5, Name = "Lab 204", BuildingCode = "C", Floor = 2, Capacity = 20, HasProjector = false, IsActive = true }
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "C# Basics", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "C# Advanced", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(12, 30, 0), EndTime = new TimeSpan(14, 0, 0), Status = "planned" },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "ASP.NET Core", Date = new DateOnly(2026, 5, 11), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Piotr Wiśniewski", Topic = "Lecture", Date = new DateOnly(2026, 5, 12), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 30, 0), Status = "cancelled" }
    };
}
