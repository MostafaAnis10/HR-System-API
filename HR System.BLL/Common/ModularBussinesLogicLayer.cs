
using HR_System.BLL.Mapper;

namespace HR_System.BLL.Common
{
    public static class ModularBussinesLogicLayer
    {
        public static IServiceCollection AddBussinesInBLL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IPayrollService, PayrollService>();
            services.AddScoped<ILeaveRequestService, LeaveRequestService>();
            services.AddScoped<IEmailService, EmailService>();


            services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));
            return services;
        }
    }
}
