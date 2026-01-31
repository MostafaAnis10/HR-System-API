using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Employee.Response
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public string? PositionName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
