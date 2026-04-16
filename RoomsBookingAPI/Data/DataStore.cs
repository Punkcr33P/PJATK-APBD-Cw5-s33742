using RoomBookingApi.Models;

namespace RoomBookingApi.Data;

public static class DataStore
{
    public static List<Room> Rooms { get; set; } = new List<Room>();
    public static List<Reservation> Reservations { get; set; } = new List<Reservation>();

    static DataStore()
    {
        Rooms.Add(new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true });
        Rooms.Add(new Room { Id = 2, Name = "Sala Wykładowa", BuildingCode = "A", Floor = 2, Capacity = 100, HasProjector = true, IsActive = true });
        Rooms.Add(new Room { Id = 3, Name = "Pokój cichy", BuildingCode = "B", Floor = 1, Capacity = 10, HasProjector = false, IsActive = true });
        Rooms.Add(new Room { Id = 4, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = false });
        Rooms.Add(new Room { Id = 5, Name = "Sala konferencyjna", BuildingCode = "C", Floor = 3, Capacity = 50, HasProjector = true, IsActive = true });

        Reservations.Add(new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Bazy danych", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = "confirmed" });
        Reservations.Add(new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Wykład z sieci", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10, 15, 0), EndTime = new TimeSpan(12, 0, 0), Status = "planned" });
        Reservations.Add(new Reservation { Id = 3, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Bazy danych - lab", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10, 15, 0), EndTime = new TimeSpan(12, 0, 0), Status = "confirmed" });
        Reservations.Add(new Reservation { Id = 4, RoomId = 3, OrganizerName = "Piotr Wiśniewski", Topic = "Konsultacje", Date = new DateTime(2026, 5, 11), StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "planned" });
        Reservations.Add(new Reservation { Id = 5, RoomId = 5, OrganizerName = "Zarząd", Topic = "Spotkanie", Date = new DateTime(2026, 5, 12), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "confirmed" });
    }
}