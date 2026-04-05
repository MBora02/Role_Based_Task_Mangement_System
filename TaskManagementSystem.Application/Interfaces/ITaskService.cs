using System;
using System.Collections.Generic;
using System.Text;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Core.Entities;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface ITaskService
    {
        TaskItem CreateTask(CreateTaskDto dto, int createdById, string role);
        List<TaskItem> GetTasks(int userId, string role);
        void UpdateTask(int taskId, UpdateTaskDto dto, int userId, string role);
        void DeleteTask(int taskId, int userId, string role);
    }
}
