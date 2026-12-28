using Microsoft.AspNetCore.Identity;

namespace BusinessManagementApi.Services;

public interface IPasswordResetService
{
    Task<string> SendResetTokenMailAsync(string email);
    Task<IdentityResult> UpdateUserPasswordAsync(string email, string token, string newPassword);
}