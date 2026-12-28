using System.Net;
using System.Text;
using BusinessManagementApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Resend;

namespace BusinessManagementApi.Services;

public class PasswordResetService : IPasswordResetService
{
    // Same message whether or not the account exists,
    // so nobody can use this endpoint to discover who is registered.
    private const string ResetRequestedMessage =
        "If an account exists for that email, a password reset link has been sent.";

    private readonly UserManager<UserModel> _userManager;
    private readonly IResend _resend;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PasswordResetService> _logger;

    public PasswordResetService(
        UserManager<UserModel> userManager,
        IResend resend,
        IConfiguration configuration,
        ILogger<PasswordResetService> logger)
    {
        _userManager = userManager;
        _resend = resend;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> SendResetTokenMailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return ResetRequestedMessage;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetLink = BuildResetLink(user.Email!, token);

        try
        {
            await SendEmailAsync(
                user.Email!,
                "Reset your password",
                BuildResetLinkEmailBody(resetLink));
        }
        catch (ResendException ex)
        {
            _logger.LogError(ex, "Failed to send password reset email for user {UserId}", user.Id);
        }

        return ResetRequestedMessage;
    }

    public async Task<IdentityResult> UpdateUserPasswordAsync(
        string email, string token, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return InvalidTokenResult();

        if (!TryDecodeToken(token, out var decodedToken))
            return InvalidTokenResult();

        // Checks the token, validates the new password, hashes and saves it.
        return await _userManager.ResetPasswordAsync(user, decodedToken, newPassword);
    }

    private string BuildResetLink(string email, string token)
    {
        var frontendUrl = GetRequiredSetting("FRONTEND_URL").TrimEnd('/');

        // Identity tokens contain characters like + and / that break inside URLs.
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        return QueryHelpers.AddQueryString(
            $"{frontendUrl}/reset-password",
            new Dictionary<string, string?>
            {
                ["email"] = email,
                ["token"] = encodedToken
            });
    }

    private static bool TryDecodeToken(string token, out string decodedToken)
    {
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            return true;
        }
        catch (FormatException)
        {
            decodedToken = string.Empty;
            return false;
        }
    }

    private async Task SendEmailAsync(string to, string subject, string htmlBody)
    {
        var message = new EmailMessage
        {
            From = $"{GetRequiredSetting("RESEND_FROM_NAME")} <{GetRequiredSetting("RESEND_FROM_EMAIL")}>",
            Subject = subject,
            HtmlBody = htmlBody
        };
        message.To.Add(to);

        await _resend.EmailSendAsync(message);
    }

    private static string BuildResetLinkEmailBody(string resetLink)
    {
        var safeLink = WebUtility.HtmlEncode(resetLink);

        return $"""
            <div style="font-family: Arial, sans-serif; max-width: 480px; margin: auto;">
                <h2>Reset your password</h2>
                <p>We received a request to reset your password.</p>
                <p>
                    <a href="{safeLink}"
                       style="background:#2563eb; color:#ffffff; padding:12px 20px; border-radius:6px; text-decoration:none; display:inline-block;">
                        Reset password
                    </a>
                </p>
                <p>This link expires in 1 hour.</p>
                <p>If you did not ask for this, you can ignore this email.</p>
            </div>
            """;
    }

    private string GetRequiredSetting(string key) =>
        _configuration[key]
        ?? throw new InvalidOperationException($"Missing configuration value: {key}");

    private IdentityResult InvalidTokenResult() =>
        IdentityResult.Failed(_userManager.ErrorDescriber.InvalidToken());
}