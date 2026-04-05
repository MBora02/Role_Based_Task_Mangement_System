using System;
using System.Collections.Generic;
using System.Text;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Core.Entities;
using TaskManagementSystem.Infrastructure.Data;

namespace TaskManagementSystem.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public TaskItem CreateTask(CreateTaskDto dto, int createdById, string role)
        {
            if (role != "Admin" && role != "Manager")
            {
                throw new Exception("You are not allowed to create task");
            }

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = "Pending",
                AssignedUserId = dto.AssignedUserId,
                CreatedById = createdById
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return task;
        }

        public void DeleteTask(int taskId, int userId, string role)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == taskId);

            if (task == null)
                throw new Exception("Task not found");

            if (role == "Admin")
            {
                _context.Tasks.Remove(task);
            }
            else if (role == "Manager")
            {
                if (task.CreatedById != userId)
                    throw new Exception("You can only delete your own tasks");

                _context.Tasks.Remove(task);
            }
            else if (role == "Worker")
            {
                throw new Exception("You are not allowed to delete tasks");
            }

            _context.SaveChanges();
        }

        public List<TaskItem> GetTasks(int userId, string role)
        {
            if (role == "Admin")
            {
                return _context.Tasks.ToList();
            }
            else if (role == "Manager")
            {
                return _context.Tasks
                    .Where(t => t.CreatedById == userId)
                    .ToList();
            }
            else // Worker
            {
                return _context.Tasks
                    .Where(t => t.AssignedUserId == userId)
                    .ToList();
            }
        }

        public void UpdateTask(int taskId, UpdateTaskDto dto, int userId, string role)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == taskId);

            if (task == null)
                throw new Exception("Task not found");

            // 🔐 ROLE LOGIC

            if (role == "Admin")
            {
                // her şeyi değiştirebilir
                task.Title = dto.Title ?? task.Title;
                task.Description = dto.Description ?? task.Description;
                task.Status = dto.Status ?? task.Status;
            }
            else if (role == "Manager")
            {
                if (task.CreatedById != userId)
                    throw new Exception("You can only update your own tasks");

                task.Title = dto.Title ?? task.Title;
                task.Description = dto.Description ?? task.Description;
                task.Status = dto.Status ?? task.Status;
            }
            else if (role == "Worker")
            {
                if (task.AssignedUserId != userId)
                    throw new Exception("You can only update your assigned tasks");

                // ❗ SADECE STATUS
                task.Status = dto.Status ?? task.Status;
            }

            _context.SaveChanges();
        }
    }
}
