using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.DTOs
{
    public class ProjectReportDto
    {
        public string ProjectName { get; set; }
        public decimal TotalHoursLogged { get; set; }
        public int TotalEmployees { get; set; }
        public decimal AvgDailyLogHours { get; set; }
        public string ProjectStatus { get; set; }
    }
}
