using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Seeders
{
  public class UserSeeder
  {
    private readonly BlogContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public UserSeeder(BlogContext dbContext, IPasswordHasher<User> passwordHasher, IConfiguration configuration)
    {
      _dbContext = dbContext;
      _passwordHasher = passwordHasher;
      _configuration = configuration;
    }
    public async Task SeedAsync()
    {
      if (!_dbContext.Users.Any())
      {
        var users = new[]
        {
            new User
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                Email = "admin@example.com",
                IsActive = true
            },
            new User
            {
                Id = Guid.NewGuid(),
                Name = "John",
                Email = "john@example.com",
                IsActive = true
            },
            new User
            {
                Id = Guid.NewGuid(),
                Name = "David",
                Email = "david@example.com",
                IsActive = true
            }
        };


        foreach (var user in users)
        {
          var exists = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email);

          if (exists != null)
            continue;

          var password = "23101993";

          user.PasswordHash = _passwordHasher
              .HashPassword(user, password);

          _dbContext.Users.Add(user);
        }

        await _dbContext.SaveChangesAsync();
      }
    }
  }
}