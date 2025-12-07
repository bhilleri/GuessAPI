using System.Text.Json.Serialization;

namespace HelloWorldApi.Models
{
    public class GuessResult
    {
        public int Guess { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public GuessResultEnum Result { get; set; }
        public int Attempts { get; set; }
    }
}
