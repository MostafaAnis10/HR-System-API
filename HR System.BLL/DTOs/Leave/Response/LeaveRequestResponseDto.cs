namespace HR_System.BLL.DTOs.Leave.Response
{
    public class LeaveRequestResponseDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public LeaveType LeaveType { get; set; }

        public LeaveStatus Status { get; set; }
    }
}
