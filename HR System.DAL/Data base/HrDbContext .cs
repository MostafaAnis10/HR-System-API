using HR_System.DAL.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HR_System.DAL.Database
{
    public class HrDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Employee> employees { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Position> positions { get; set; }
        public DbSet<AttendanceRecord> attendanceRecords { get; set; }
        public DbSet<LeaveRequest> leaveRequests { get; set; }
        public DbSet<Payroll> payrolls { get; set; }
        public DbSet<Notification> notifications { get; set; }


        public HrDbContext(DbContextOptions<HrDbContext> options):base(options) 
        {
            
        }
               
    }
}
