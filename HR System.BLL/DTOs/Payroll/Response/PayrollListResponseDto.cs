namespace HR_System.BLL.DTOs.Payroll.Response
{
    public class PayrollListResponseDto
    {
        public int Id { get; set; }

        public string EmployeeName { get; set; } = null!;

        public decimal NetSalary { get; set; }

        public DateTime SalaryMonth { get; set; }

        public bool IsPaid { get; set; }
    }
}
