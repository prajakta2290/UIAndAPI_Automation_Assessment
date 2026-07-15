using Newtonsoft.Json;

namespace UIAndAPI_Automation.API.Models
{
    public class BookingDates
    {
        [JsonProperty("checkin")]
        public string Checkin { get; set; } = string.Empty;

        [JsonProperty("checkout")]
        public string Checkout { get; set; } = string.Empty;
    }
}