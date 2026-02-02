namespace HR_System.BLL.DTOs.Attendance.Response
{
    public class AttendanceResponseDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public DateTime AttendanceDate { get; set; }

        public double? TotalHours
        {
            get
            {
                if (CheckOut == null) return null;

                return (CheckOut.Value - CheckIn).TotalHours;
            }
        }
    }
}
