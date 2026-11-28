using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoApi.Dtos
{
    public class CurrentUserDto
    {

      public Guid Id { get; set; }
      public required string Name { get; set; }
      public required string Email { get; set; }
      public bool IsActive { get; set; }
      public DateTime CreatedTimestamp { get; set; }
        
    }
}