namespace HR_System.BLL.DTOs.Payroll.Request
{
    public class CreatePayrollRequestDto
    {
        public int EmployeeId { get; set; }

        public decimal BaseSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Deduction { get; set; }

        public DateTime SalaryMonth { get; set; }

        public string? Notes { get; set; }
    }
}
