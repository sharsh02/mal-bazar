using malBazarLib.Entities;
using Microsoft.EntityFrameworkCore;

namespace malBazar.Configuration
{
    public class UserDeletedMiddleware
    {
        private readonly RequestDelegate _next;

        public UserDeletedMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, DatabaseContext db)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.User.FindFirst("userId")?.Value;
                if (long.TryParse(userIdClaim, out var userId))
                {
                    bool userExists = await db.Users.AnyAsync(u => u.Id == userId && !u.IsRemove);

                    if (!userExists)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }
                }
            }

            await _next(context);
        }
    }

}
