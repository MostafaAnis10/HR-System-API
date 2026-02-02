using HR_System.BLL.DTOs.Leave.Request;
using HR_System.BLL.DTOs.Leave.Response;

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
            //=============================================Position==========================================================
            CreateMap<Position, PositionResponseDto>()
               .ForMember(d => d.EmployeesCount,
                   opt => opt.MapFrom(s => s.Employees.Count));

            CreateMap<Position, PositionListResponseDto>();

            CreateMap<CreatePositionRequestDto, Position>();

            CreateMap<UpdatePositionRequestDto, Position>();

            //=============================================Attendance==========================================================
            CreateMap<AttendanceRecord, AttendanceResponseDto>()
               .ForMember(d => d.EmployeeName,
                   opt => opt.MapFrom(s => s.Employee.Name));

            CreateMap<AttendanceRecord, AttendanceListResponseDto>()
                .ForMember(d => d.EmployeeName,
                    opt => opt.MapFrom(s => s.Employee.Name));

            CreateMap<CreateAttendanceRequestDto, AttendanceRecord>()
                .ForMember(d => d.CheckIn,
                    opt => opt.MapFrom(s =>
                        s.CheckIn ?? DateTime.Now));

            //=============================================Payroll==========================================================
            CreateMap<Payroll, PayrollResponseDto>()
    .ForMember(d => d.EmployeeName,
        opt => opt.MapFrom(s => s.Employee.Name));

            CreateMap<CreatePayrollRequestDto, Payroll>();

            CreateMap<UpdatePayrollRequestDto, Payroll>();

            //=============================================LeaveRequest==========================================================
            CreateMap<LeaveRequest, LeaveRequestResponseDto>()
    .ForMember(d => d.EmployeeName,
        opt => opt.MapFrom(s => s.Employee.Name));

            CreateMap<LeaveRequest, LeaveRequestListDto>()
                .ForMember(d => d.EmployeeName,
                    opt => opt.MapFrom(s => s.Employee.Name));

            CreateMap<CreateLeaveRequestDto, LeaveRequest>();

            CreateMap<UpdateLeaveRequestDto, LeaveRequest>();


        }
    }
}
