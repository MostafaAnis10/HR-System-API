using HR_System.DAL.Common;
using HR_System.BLL.Common;
using HR_System.DAL.Database;
using Microsoft.EntityFrameworkCore;

namespace HR_System_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            var conectionString = builder.Configuration.GetConnectionString("HR");

            builder.Services.AddDbContext<HrDbContext>(options =>
              options.UseSqlServer(
                  builder.Configuration.GetConnectionString("HR")
              ));

            //Dependancy Injection
            //Repo
            builder.Services.AddBussinesInDAL();
            //builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            //Services
            builder.Services.AddBussinesInBLL();
            //builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
