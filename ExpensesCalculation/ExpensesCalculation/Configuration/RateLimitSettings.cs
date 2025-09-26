namespace ExpensesCalculation.Configuration
{
    public class RateLimitSettings
    {
        public int PermitLimit { get; set; } = 100;
        public int WindowInMinutes { get; set; } = 1;
        public int QueueLimit { get; set; } = 2;
        public int MaxConcurrentRequests { get; set; } = 10;
    }
}