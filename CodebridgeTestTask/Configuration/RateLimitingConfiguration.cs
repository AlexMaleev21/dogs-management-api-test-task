namespace CodebridgeTestTask.Configuration
{
    public class RateLimitingConfiguration
    {
        public int MaxRequests { get; set; }
        public int TimeWindowSeconds { get; set; }
        public bool IsEnabled { get; set; }
    }
}
