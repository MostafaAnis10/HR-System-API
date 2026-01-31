using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Employee.Response
{
    //للجداول والبحث
    public class EmployeeListResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public string? File { get; set; }

        public DateTime CreateOn { get; set; }

        public bool IsDeleted { get; set; }

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int? PositionId { get; set; }
        public string? PositionName { get; set; }
    }
}
