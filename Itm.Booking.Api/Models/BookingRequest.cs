namespace Itm.Booking.Api.Models
{
    public class BookingRequest
    {
        public int EventId { get; set; }
        public int Tickets { get; set; }
        public string DiscountCode { get; set; }
    }
}
