using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Domain.Entities
{
    public class EmployeeProjectLog
    {
        public int LogId { get; set; }
        public Guid ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime LogDate { get; set; }
        public decimal HoursLogged { get; set; }

        public Project? Project { get; set; }
    }
}
