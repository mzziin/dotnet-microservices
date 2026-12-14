namespace BookingService.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public int Quantity { get; set; }
}
