CREATE TABLE Projects (
    ProjectId UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(200),
    Manager NVARCHAR(100),
    StartDate DATETIME,
    EndDate DATETIME
);

CREATE TABLE EmployeeProjectLogs (
    LogId INT IDENTITY PRIMARY KEY,
    ProjectId UNIQUEIDENTIFIER,
    EmployeeId INT,
    LogDate DATETIME,
    HoursLogged DECIMAL(10,2),
    FOREIGN KEY (ProjectId) REFERENCES Projects(ProjectId)
);