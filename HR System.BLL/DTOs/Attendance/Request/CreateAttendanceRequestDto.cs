namespace HR_System.BLL.DTOs.Attendance.Request
{
    public class CreateAttendanceRequestDto
    {
        [Required]
        public int EmployeeId { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime AttendanceDate { get; set; } = DateTime.Now.Date;
    }
}
