namespace HotelManagementSystem.Models;

public enum RoomType
{
    Single,
    Double
}

public enum CleaningStatus
{
    Dirty,
    InProgress,
    Clean,
    Inspected,
    OutOfService
}

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; }
    public RoomType Type { get; set; }
    public decimal PricePerNight { get; set; }
    public bool IsAvailable { get; set; }
    public CleaningStatus CleaningStatus { get; set; } = CleaningStatus.Dirty;
}
