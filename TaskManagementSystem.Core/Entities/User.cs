using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagementSystem.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public string Role { get; set; }
        public ICollection<TaskItem> AssignedTasks { get; set; }
        public ICollection<TaskItem> CreatedTasks { get; set; }
    }
}
