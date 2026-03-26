using System;
using System.Collections.Generic;
using System.Text;
using TaskManagementSystem.Core.Entities;

namespace TaskManagementSystem.Application.Interfaces
{
    public interface IUserService
    {
        User GetByUsername(string username);
    }
}
