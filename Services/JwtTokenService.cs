using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace TodoApi.Services
{
  public class JwtTokenService : IJwtTokenService
  {
    private readonly JwtSettings _settings;
    public JwtTokenService(IOptions<JwtSettings> settings)
    {
      _settings = settings.Value;
    }
    public string GenerateToken(Guid userId)
    {
      var claims = new[] {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                userId.ToString()
            ),
            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            )
        };

      var key = new SymmetricSecurityKey(
      Encoding.UTF8.GetBytes(_settings.Key)
  );
      var credentials = new SigningCredentials(
              key,
              SecurityAlgorithms.HmacSha256
          );
      var now = DateTime.UtcNow;

      var token = new JwtSecurityToken(
          issuer: _settings.Issuer,
          audience: _settings.Audience,
          claims: claims,
          notBefore: now,
          expires: now.AddMinutes(
              _settings.ExpirationInMinutes
          ),
          signingCredentials: credentials
      );

      return new JwtSecurityTokenHandler()
          .WriteToken(token);
    }
  }
}