using BusinessManagementApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace BusinessManagementApi.Middleware;

public class UserExistsMiddleware
{
    private readonly RequestDelegate _next;

    public UserExistsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserManager<UserModel> userManager)
    {
        var isPublic = context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null;

        if (!isPublic && context.User.Identity?.IsAuthenticated == true)
        {
            // reads the user ID from the cookie, then looks in AspNetUsers
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("User does not exist.");
                return;
            }

            context.Items["CurrentUser"] = user;
        }

        await _next(context);
    }
}