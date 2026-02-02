namespace HR_System.BLL.DTOs.Leave.Request
{
    public class UpdateLeaveRequestDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        [Required]
        public DateTime ToDate { get; set; }

        [Required]
        public LeaveType LeaveType { get; set; }
    }
}
