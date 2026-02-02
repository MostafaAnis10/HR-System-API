namespace HR_System.BLL.DTOs.Payroll.Request
{
    public class UpdatePayrollRequestDto
    {
        public int Id { get; set; }

        public decimal BaseSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Deduction { get; set; }

        public DateTime SalaryMonth { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? Notes { get; set; }
    }
}
