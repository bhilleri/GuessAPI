namespace HelloWorldApi.Models
{
    public class GameStat
    {
        public int MaxAllowed { get; set; }
        public int MinAllowed { get; set; }
        public int UserTryHigh { get; set; }
        public int UserTryLow { get; set; }
        public int NumberOfAttempts { get; set; }
    }
}
