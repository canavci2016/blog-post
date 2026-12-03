using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoApi.Services
{
  public interface IJwtTokenService
  {
    string GenerateToken(Guid userId);
  }
}