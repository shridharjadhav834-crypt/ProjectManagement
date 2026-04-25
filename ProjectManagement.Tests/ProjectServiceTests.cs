using Xunit;
using Moq;
using AutoMapper;
using ProjectManagement.Application.Services;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Mapping;

namespace ProjectManagement.Tests;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _repo;
    private readonly Mock<IUnitOfWork> _uow;
    private readonly IMapper _mapper;
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _repo = new Mock<IProjectRepository>();
        _uow = new Mock<IUnitOfWork>();

       
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        _mapper = config.CreateMapper();

        _service = new ProjectService(
            _repo.Object,
            _uow.Object,
            _mapper
        );
    }

    [Fact]
    public async Task CreateProject_Should_Save_Project_And_Log()
    {
        // Arrange
        var dto = new ProjectCreateDto
        {
            Name = "Test Project",
            Manager = "John Doe",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(5),
            EmployeeId = 1,
            HoursLogged = 5
        };

        _repo.Setup(x => x.AddAsync(It.IsAny<Project>()))
             .Returns(Task.CompletedTask);

        _repo.Setup(x => x.AddLogAsync(It.IsAny<EmployeeProjectLog>()))
             .Returns(Task.CompletedTask);

        _uow.Setup(x => x.SaveAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _service.Add(dto);

        // Assert
        _repo.Verify(x => x.AddAsync(It.IsAny<Project>()), Times.Once);
        _repo.Verify(x => x.AddLogAsync(It.IsAny<EmployeeProjectLog>()), Times.Once);  
        _uow.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Fact]
    public void Dummy_Test_Should_Pass()
    {
        Assert.True(true);
    }
}