using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exam10.Models
{
    public class TaskItem
    {
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; }=null!;
    }
}