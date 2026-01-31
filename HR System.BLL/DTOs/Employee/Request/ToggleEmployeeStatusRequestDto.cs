using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Employee.Request
{
    public class ToggleEmployeeStatusRequestDto
    {
        public int Id { get; set; }

        public string UserName { get; set; }
    }
}
