using System;
using System.Collections.Generic;
using System.Text;
using TaskManagementSystem.Application.DTOs;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface ITaskService
    {
        void CreateTask(CreateTaskDto dto, int managerId);
        void UpdateStatus(UpdateStatusDto dto, int userId);
        List<Task> GetAll();
    }
}
