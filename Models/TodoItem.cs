using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace todo.Models
{
    public class TodoItem
    {
        public Guid Id { get; set; }
        // guid stands for globally unique identifier
        public bool IsDone { get; set; }

        [Required]
        public string Title { get; set;}

        public DateTimeOffset? DueAt { get; set;}
    }
}