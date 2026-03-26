using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagementSystem.Application.DTOs
{
    public class UpdateStatusDto
    {
        public int TaskId { get; set; }
        public string Status { get; set; }
    }
}
