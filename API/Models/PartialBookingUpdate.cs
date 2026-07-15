using Newtonsoft.Json;

namespace UIAndAPI_Automation.API.Models
{
    public class PartialBookingUpdate
    {
        [JsonProperty("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonProperty("additionalneeds")]
        public string Additionalneeds { get; set; } = string.Empty;
    }
}
