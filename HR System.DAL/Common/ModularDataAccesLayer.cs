
using HR_System.DAL.Repo.Abstraction;
using HR_System.DAL.Repo.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace HR_System.DAL.Common
{
    public static class ModularDataAccesLayer 
    {
        public static IServiceCollection AddBussinesInDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();

            return services;
        }
    }
}
