using System.ComponentModel.DataAnnotations;

namespace BusinessManagementApi.Dtos;

public record ForgotPasswordRequest(
    [Required, EmailAddress] string Email);

public record ResetPasswordRequest(
    [Required, EmailAddress] string Email,
    [Required] string Token,
    [Required] string NewPassword);