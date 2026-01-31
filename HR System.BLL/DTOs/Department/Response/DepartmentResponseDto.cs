using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Department.Response
{
    public class DepartmentResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime CreateOn { get; set; }

        public bool IsDeleted { get; set; }

        public int EmployeesCount { get; set; }
    }
}
