using HR_System.BLL.DTOs.Department.Request;
using HR_System.BLL.DTOs.Department.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.Service.Abstraction
{
    public interface IDepartmentService
    {
        Response<List<DepartmentListResponseDto>> GetAllDepartments();
        Response<DepartmentResponseDto> EditDepartment(UpdateDepartmentRequestDto model);
        Response<DepartmentResponseDto> CreateDepartment(CreateDepartmentRequestDto model);
        Response<DepartmentResponseDto> GetDepartmentById(int id);
        Response<bool> ToggleStatus(int id);
    }
}
