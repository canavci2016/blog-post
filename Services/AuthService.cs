using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services
{
  public class AuthService
  {
    private readonly BlogContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(
        BlogContext dbContext,
        IJwtTokenService jwtTokenService,
        IPasswordHasher<User> passwordHasher)
    {
      _dbContext = dbContext;
      _jwtTokenService = jwtTokenService;
      _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request)
    {
      var user = await _dbContext.Users
          .FirstOrDefaultAsync(x =>
              x.Email == request.Email &&
              x.IsActive);

      if (user == null)
        return null;

      var result = _passwordHasher.VerifyHashedPassword(
          user,
          user.PasswordHash,
          request.Password
      );

      if (result == PasswordVerificationResult.Failed)
        return null;

      var token = _jwtTokenService.GenerateToken(user.Id);

      return new LoginResponse
      {
        AccessToken = token
      };
    }
  }
}