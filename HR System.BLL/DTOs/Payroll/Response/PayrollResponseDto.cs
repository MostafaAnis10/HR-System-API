namespace HR_System.BLL.DTOs.Payroll.Response
{
    public class PayrollResponseDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public decimal BaseSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Deduction { get; set; }

        public decimal NetSalary { get; set; }

        public DateTime SalaryMonth { get; set; }

        public DateTime? PaymentDate { get; set; }

        public bool IsPaid { get; set; }

        public string? Notes { get; set; }
    }
}
