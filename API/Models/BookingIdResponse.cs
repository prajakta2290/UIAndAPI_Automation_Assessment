using Newtonsoft.Json;

namespace UIAndAPI_Automation.API.Models
{
    public class BookingIdResponse
    {
        [JsonProperty("bookingid")]
        public int BookingId { get; set; }
    }
}