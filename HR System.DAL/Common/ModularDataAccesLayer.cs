namespace HR_System.DAL.Common
{
    public static class ModularDataAccesLayer 
    {
        public static IServiceCollection AddBussinesInDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            services.AddScoped<IPositionRepo, PositionRepo>();
           services.AddScoped<IAttendanceRepo, AttendanceRepo>();
           services.AddScoped<IPayrollRepo, PayrollRepo>();
           services.AddScoped<ILeaveRequestRepo, LeaveRequestRepo>();

            return services;
        }
    }
}
