using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TodoApi.Dtos;

namespace TodoApi.Controllers
{
  [Route("api/[controller]")]
  public class ProfileController : ControllerBase
  {
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(ILogger<ProfileController> logger)
    {
      _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
      var user = HttpContext.Items["CurrentUser"]
     as CurrentUserDto;

      if (user == null)
        return Unauthorized();

      return Ok(new
      {
        user.Id,
        user.Email,
        user.Name
      });
    }

    [HttpGet("error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return Problem("Error!");
    }
  }
}