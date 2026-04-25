using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Application.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository repo, IUnitOfWork uow, IMapper mapper)
        {
            _repo = repo;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<ProjectDto>> GetAll()
        {
            var data = await _repo.GetAllAsync();
            return _mapper.Map<List<ProjectDto>>(data);
        }

        public async Task Add(ProjectCreateDto dto)
        {
            var entity = _mapper.Map<Project>(dto);
            entity.ProjectId = Guid.NewGuid();

            await _repo.AddAsync(entity);

            var log = new EmployeeProjectLog
            {
                ProjectId = entity.ProjectId,
                EmployeeId = dto.EmployeeId,
                LogDate = DateTime.UtcNow,
                HoursLogged = dto.HoursLogged
            };
            await _repo.AddLogAsync(log);
            await _uow.SaveAsync();
        }

        public async Task<List<ProjectReportDto>> GetReport()
        {
            var projects = await _repo.GetAllAsync();
            var logs = await _repo.GetLogsAsync();
            var today = DateTime.UtcNow.Date;

            var result = projects
                .GroupJoin(logs,
                    p => p.ProjectId,
                    l => l.ProjectId,
                    (p, l) => new { p, l })
                .Select(x => new ProjectReportDto
                {
                    ProjectName = x.p.Name,
                    TotalHoursLogged = x.l.Sum(s => s.HoursLogged),
                    TotalEmployees = x.l.Select(s => s.EmployeeId).Distinct().Count(),
                    AvgDailyLogHours = x.l.Any()
                        ? x.l.Sum(s => s.HoursLogged) /
                          ((x.l.Max(s => s.LogDate) - x.l.Min(s => s.LogDate)).Days + 1)
                        : 0,
                    ProjectStatus = x.p.EndDate > today ? "On Track" : "Delayed"
                })
                .ToList();

            return result;
        }
    }
}
