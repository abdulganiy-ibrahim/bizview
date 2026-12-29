using System.Threading.RateLimiting;

namespace BusinessManagementApi.RateLimiting;

// Layer 2: limits by account (the email typed in), however many IPs are used.
public sealed class AccountRateLimiter : IDisposable
{
    private readonly PartitionedRateLimiter<string> _forgotPassword =
        CreateLimiter(permitLimit: 3, TimeSpan.FromHours(1));

    private readonly PartitionedRateLimiter<string> _resetPassword =
        CreateLimiter(permitLimit: 5, TimeSpan.FromMinutes(15));

    public bool AllowForgotPassword(string email) => TryAcquire(_forgotPassword, email);

    public bool AllowResetPassword(string email) => TryAcquire(_resetPassword, email);

    private static bool TryAcquire(PartitionedRateLimiter<string> limiter, string email)
    {
        // So that "Ali@x.com" and "ali@x.com " share one counter.
        var key = email.Trim().ToUpperInvariant();

        using var lease = limiter.AttemptAcquire(key);
        return lease.IsAcquired;
    }

    private static PartitionedRateLimiter<string> CreateLimiter(int permitLimit, TimeSpan window) =>
        PartitionedRateLimiter.Create<string, string>(key =>
            RateLimitPartition.GetFixedWindowLimiter(
                key,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = window,
                    QueueLimit = 0
                }));

    public void Dispose()
    {
        _forgotPassword.Dispose();
        _resetPassword.Dispose();
    }
}