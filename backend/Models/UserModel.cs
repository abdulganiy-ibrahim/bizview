using Microsoft.AspNetCore.Identity;

namespace BusinessManagementApi.Models;

public class UserModel : IdentityUser<Guid>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}