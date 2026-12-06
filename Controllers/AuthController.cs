using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Services;
using TodoApi.Models;

namespace TodoApi.Controllers
{

  [ApiController]
  [Route("api/auth")]
  public class AuthController : ControllerBase
  {
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
      _authService = authService;
    }
    [HttpGet("login")]
    public async Task<IActionResult> Login([FromQuery] LoginRequest request)
    {
      var response = await _authService.LoginAsync(request);
      if (response == null)
        return Unauthorized(new
        {
          Message = "Invalid email or password."
        });
      return Ok(response);
    }
  }
}