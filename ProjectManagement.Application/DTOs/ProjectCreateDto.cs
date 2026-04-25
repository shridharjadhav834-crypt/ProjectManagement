using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.DTOs
{
    // Note: Using IValidatableObject because we need to compare StartDate and EndDate
    // This type of validation cannot be done using only [Required] or other attributes
    public class ProjectCreateDto : IValidatableObject
    {
        public string Name { get; set; }
        public string Manager { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int EmployeeId { get; set; }
        public decimal HoursLogged { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var errors = new List<ValidationResult>();

            if (string.IsNullOrWhiteSpace(Name))
                errors.Add(new ValidationResult("Project Name is required", new[] { nameof(Name) }));

            if (string.IsNullOrWhiteSpace(Manager))
                errors.Add(new ValidationResult("Manager is required", new[] { nameof(Manager) }));

            if (StartDate == default)
                errors.Add(new ValidationResult("StartDate is required", new[] { nameof(StartDate) }));

            if (EndDate == default)
                errors.Add(new ValidationResult("EndDate is required", new[] { nameof(EndDate) }));

            if (StartDate != default && EndDate != default && EndDate <= StartDate)
                errors.Add(new ValidationResult("EndDate must be greater than StartDate"));

            return errors;
        }

    }
}
