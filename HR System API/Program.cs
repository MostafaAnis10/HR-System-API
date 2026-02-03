using HR_System.BLL.Common;
using HR_System.DAL.Common;
using HR_System.DAL.Database;
using HR_System.DAL.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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

            builder.Services.AddAuthentication(op =>
            op.DefaultAuthenticateScheme = "MySchema")
                .AddJwtBearer("MySchema", option =>
                {
                    string secretKey = "ThisIsMyVerySecureAndLongSecretKeyForHRSystem2026";
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                    option.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = key,
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                    };

                });


            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Allow spaces and some extra chars in username
                options.User.AllowedUserNameCharacters =
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._ @+";

                // Password policy 
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.SignIn.RequireConfirmedEmail = true;
            })
           .AddRoles<IdentityRole>()
           .AddEntityFrameworkStores<HrDbContext>()
           .AddDefaultTokenProviders();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
