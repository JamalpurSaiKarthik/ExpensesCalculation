namespace ExpensesCalculation.Configuration
{
    public class ApplicationSettings
    {
        public ConnectionStrings ConnectionStrings { get; set; } = new();
        public SecuritySettings Security { get; set; } = new();
        public CacheSettings Cache { get; set; } = new();
        public RateLimitSettings RateLimit { get; set; } = new();
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }

    public class SecuritySettings
    {
        public int SessionTimeoutMinutes { get; set; } = 30;
        public bool RequireHttps { get; set; } = true;
        public CookieSettings Cookie { get; set; } = new();
    }

    public class CookieSettings
    {
        public bool HttpOnly { get; set; } = true;
        public bool SecurePolicy { get; set; } = true;
        public bool IsEssential { get; set; } = true;
    }

    public class CacheSettings
    {
        public int DefaultExpirationMinutes { get; set; } = 10;
        public int ExpensesExpirationMinutes { get; set; } = 5;
        public int OptionsExpirationMinutes { get; set; } = 10;
    }

    public class RateLimitSettings
    {
        public int PermitLimit { get; set; } = 100;
        public int WindowInMinutes { get; set; } = 1;
        public int QueueLimit { get; set; } = 2;
        public int MaxConcurrentRequests { get; set; } = 10;
    }
}