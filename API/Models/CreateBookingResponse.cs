using Newtonsoft.Json;

namespace UIAndAPI_Automation.API.Models
{
    public class CreateBookingResponse
    {
        [JsonProperty("bookingid")]
        public int BookingId { get; set; }

        [JsonProperty("booking")]
        public Booking Booking { get; set; } = new Booking();
    }
}