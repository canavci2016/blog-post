using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Dtos;

namespace TodoApi.Middlewares
{
  public class CurrentUserMiddleware
  {
    private readonly RequestDelegate _next;

    public CurrentUserMiddleware(RequestDelegate next)
    {
      _next = next;
    }

    public async Task InvokeAsync(HttpContext context,BlogContext dbContext)
    {
      if (context.User.Identity?.IsAuthenticated == true)
      {
        var userId = context.User.FindFirst(
            ClaimTypes.NameIdentifier
        )?.Value;

        if (Guid.TryParse(userId, out var id))
        {
          var user = await dbContext.Users
              .AsNoTracking()
              .Where(x => x.Id == id && x.IsActive)
              .Select(x => new CurrentUserDto
              {
                Id = x.Id,
                Email = x.Email,
                Name = x.Name,
                IsActive = x.IsActive,
                CreatedTimestamp = x.CreatedTimestamp
              })
              .FirstOrDefaultAsync();

          if (user == null)
          {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;
            return;
          }

          context.Items["CurrentUser"] = user;
        }
        else
        {
          context.Response.StatusCode =
              StatusCodes.Status401Unauthorized;
          return;
        }
      }
      // Custom logic to set the current user can be added here

      await _next(context);
    }

  }
}