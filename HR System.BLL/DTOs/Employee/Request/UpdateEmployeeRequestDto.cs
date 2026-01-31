using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HR_System.BLL.DTOs.Employee.Request
{
    public class UpdateEmployeeRequestDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public decimal Salary { get; set; }

        public int? DepartmentId { get; set; }

        public int? PositionId { get; set; }
        
        public string? File { get; set; } 
    }
}
