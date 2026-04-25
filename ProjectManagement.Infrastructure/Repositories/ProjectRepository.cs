using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllAsync()
            => await _context.Projects.ToListAsync();

        public async Task AddAsync(Project project)
            => await _context.Projects.AddAsync(project);

        public async Task<List<EmployeeProjectLog>> GetLogsAsync()
            => await _context.EmployeeProjectLogs.ToListAsync();


        public async Task AddLogAsync(EmployeeProjectLog log)
        {
            await _context.EmployeeProjectLogs.AddAsync(log); 
        }
    }
}
