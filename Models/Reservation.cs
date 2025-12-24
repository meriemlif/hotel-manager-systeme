using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models;

public enum ReservationStatus
{
    Confirmed,
    Cancelled,
    NoShow
}

public class Reservation
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckInDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime CheckOutDate { get; set; }

    // Navigation properties
    public Client? Client { get; set; }
    public Room? Room { get; set; }

    // Calculated properties
    public int NumberOfNights => (CheckOutDate - CheckInDate).Days;
    public decimal TotalPrice => NumberOfNights * Room?.PricePerNight ?? 0;

    public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;
}
