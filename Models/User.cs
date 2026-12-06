using System;
using System.Collections.Generic;
using TodoApi.Models;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApi.Models
{
  public class User
  {
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedTimestamp { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
  }
}