using System.ComponentModel.DataAnnotations;

namespace BusinessManagementApi.Dtos;

public record ForgotPasswordRequest(
    [Required, EmailAddress, MaxLength(256)] string Email);

public record ResetPasswordRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required] string Token,
    [Required] string NewPassword);