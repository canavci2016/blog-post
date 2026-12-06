using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoApi.Services
{
  public class LoginResponse
  {
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
  }
}