
namespace HR_System.DAL.Entity
{
    public class Payroll
    {
        public int Id { get; set; }

        // الربط بالموظف
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        // التفاصيل المالية
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deduction { get; set; }

        // حساب صافي الراتب  (Calculated Property)
        public decimal NetSalary => BaseSalary + Bonus - Deduction;

        // التوقيت والحالة
        public DateTime SalaryMonth { get; set; } // الشهر المستحق عنه الراتب
        public DateTime? PaymentDate { get; set; } // تاريخ الدفع الفعلي 
        public bool IsPaid { get; set; } = false; // حالة الدفع

        // ملاحظات إضافية (لتوضيح سبب الخصم أو المكافأة)
        public string? Notes { get; set; }
    }
}
