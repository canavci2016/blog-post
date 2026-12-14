using System;
using System.Collections.Generic;
using TodoApi.Models;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApi.Models
{
  public class Blog
  {
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; } = string.Empty;

    [NotMapped]
    public string Author { get; set; } = string.Empty;

    public List<Post> Posts { get; set; }

    public DateTime CreatedTimestamp { get; set; }


  }
}