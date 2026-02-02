namespace HR_System.BLL.DTOs.Attendance.Response
{
    public class AttendanceListResponseDto
    {
        public int Id { get; set; }

        public string EmployeeName { get; set; }

        public DateTime AttendanceDate { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }
    }
}
