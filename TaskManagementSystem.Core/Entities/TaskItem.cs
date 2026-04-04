using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagementSystem.Core.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public string Status { get; set; }

        public int AssignedUserId { get; set; }
        public User AssignedUser { get; set; }

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }
    }
}
