using Newtonsoft.Json;

namespace UIAndAPI_Automation.API.Models
{
    public class Booking
    {
        [JsonProperty("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonProperty("lastname")]
        public string Lastname { get; set; } = string.Empty;

        [JsonProperty("totalprice")]
        public int Totalprice { get; set; }

        [JsonProperty("depositpaid")]
        public bool Depositpaid { get; set; }

        [JsonProperty("bookingdates")]
        public BookingDates Bookingdates { get; set; } = new BookingDates();

        [JsonProperty("additionalneeds")]
        public string Additionalneeds { get; set; } = string.Empty;
    }
}
