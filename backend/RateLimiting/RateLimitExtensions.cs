using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessManagementApi.RateLimiting;

// Layer 1: limits by IP address, checked before the controller runs.
public static class RateLimitingExtensions
{
    public const string ForgotPasswordPolicy = "forgot-password";
    public const string ResetPasswordPolicy = "reset-password";

    public static IServiceCollection AddPasswordRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddIpPolicy(ForgotPasswordPolicy, permitLimit: 5, TimeSpan.FromMinutes(15));
            options.AddIpPolicy(ResetPasswordPolicy, permitLimit: 10, TimeSpan.FromMinutes(15));

            options.OnRejected = async (context, cancellationToken) =>
            {
                var response = context.HttpContext.Response;

                // Tell the caller how many seconds to wait.
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                await response.WriteAsJsonAsync(
                    new { errors = new[] { "Too many requests. Please try again later." } },
                    cancellationToken);
            };
        });

        // Layer 2 (singleton so the counters survive between requests)
        services.AddSingleton<AccountRateLimiter>();

        return services;
    }

    private static void AddIpPolicy(
        this RateLimiterOptions options, string name, int permitLimit, TimeSpan window)
    {
        options.AddPolicy(name, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = window,
                    QueueLimit = 0 // reject immediately, don't make requests wait
                }));
    }
}