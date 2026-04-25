using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync();
        Task AddAsync(Project project);
        Task<List<EmployeeProjectLog>> GetLogsAsync();
        Task AddLogAsync(EmployeeProjectLog log);
    }
}
