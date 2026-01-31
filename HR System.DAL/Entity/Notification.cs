
using HR_System.DAL.Enum;

namespace HR_System.DAL.Entity
{
    public class Notification
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;

        public NotificationType Type { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
