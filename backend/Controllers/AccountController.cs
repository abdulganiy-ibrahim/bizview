using BusinessManagementApi.Dtos;
using BusinessManagementApi.RateLimiting;
using BusinessManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessManagementApi.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IPasswordResetService _passwordResetService;
    private readonly AccountRateLimiter _accountLimiter;

    public AccountController(
        IPasswordResetService passwordResetService,
        AccountRateLimiter accountLimiter)
    {
        _passwordResetService = passwordResetService;
        _accountLimiter = accountLimiter;
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.ForgotPasswordPolicy)]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        if (!_accountLimiter.AllowForgotPassword(request.Email))
            return TooManyRequests();

        var message = await _passwordResetService.SendResetTokenMailAsync(request.Email);
        return Ok(new { message });
    }

    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.ResetPasswordPolicy)]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        if (!_accountLimiter.AllowResetPassword(request.Email))
            return TooManyRequests();

        var result = await _passwordResetService.UpdateUserPasswordAsync(
            request.Email, request.Token, request.NewPassword);

        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        return Ok(new { message = "Password has been reset. You can now log in." });
    }

    private ObjectResult TooManyRequests() =>
        StatusCode(
            StatusCodes.Status429TooManyRequests,
            new { errors = new[] { "Too many requests. Please try again later." } });
}