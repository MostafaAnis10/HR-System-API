using HR_System.BLL.DTOs.Employee.Request;
using HR_System.BLL.DTOs.Employee.Response;

namespace HR_System.BLL.Service.Abstraction
{
    public interface IEmployeeService
    {
       
        Response<List<EmployeeListResponseDto>> GetAllActive();
        
        Response<EmployeeResponseDto> GetById(int id);
        
        Response<CreateEmployeeRequestDto> Create(CreateEmployeeRequestDto model);

        Response<UpdateEmployeeRequestDto> Update(UpdateEmployeeRequestDto model);

        Response<bool> ToggleStatus(int id);
    }
}
