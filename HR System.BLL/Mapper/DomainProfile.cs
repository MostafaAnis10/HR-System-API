
using HR_System.BLL.DTOs.Department.Request;
using HR_System.BLL.DTOs.Department.Response;
using HR_System.BLL.DTOs.Employee.Request;
using HR_System.BLL.DTOs.Employee.Response;

namespace HR_System.BLL.Mapper
{
    public class DomainProfile : Profile
    {

        public DomainProfile()
        {
            //=============================================Employee==========================================================
            CreateMap<Employee, EmployeeResponseDto>()
                    .ForMember(d => d.DepartmentName,
                        opt => opt.MapFrom(s => s.Department.Name))
                    .ForMember(d => d.PositionName,
                        opt => opt.MapFrom(s => s.Position.Title));

            CreateMap<Employee, EmployeeListResponseDto>()
                .ForMember(d => d.DepartmentName,
                    opt => opt.MapFrom(s => s.Department.Name));

            CreateMap<CreateEmployeeRequestDto, Employee>();

            CreateMap<UpdateEmployeeRequestDto, Employee>();

            //=============================================Department==========================================================
            CreateMap<Department, DepartmentResponseDto>()
             .ForMember(d => d.EmployeesCount,
                 opt => opt.MapFrom(s => s.Employees.Count));

            CreateMap<Department, DepartmentListResponseDto>();

            CreateMap<CreateDepartmentRequestDto, Department>();

            CreateMap<UpdateDepartmentRequestDto, Department>();

        }
    }
}
