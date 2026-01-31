
using HR_System.BLL.Mapper;

namespace HR_System.BLL.Common
{
    public static class ModularBussinesLogicLayer
    {
        public static IServiceCollection AddBussinesInBLL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();


            services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));
            return services;
        }
    }
}
