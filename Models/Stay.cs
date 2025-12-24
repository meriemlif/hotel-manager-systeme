using System;

namespace HotelManagementSystem.Models
{
    public enum StayStatus
    {
        Upcoming,
        CheckedIn,
        CheckedOut,
        NoShow
    }

    public class Stay
    {
        public int Id { get; set; }
        public int? ReservationId { get; set; }
        public int RoomId { get; set; }
        public int? ClientId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public StayStatus Status { get; set; } = StayStatus.Upcoming;
        public string? Notes { get; set; }

        // Helper properties for views
        public Client? Client { get; set; }
        public Room? Room { get; set; }
    }
}