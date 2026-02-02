namespace HR_System.BLL.Service.Implementation
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepo payrollRepo;
        private readonly IMapper mapper;
        private readonly IAttendanceRepo attendanceRepo;
        private readonly IEmployeeRepo employeeRepo;

        public PayrollService(IPayrollRepo payrollRepo, IMapper mapper, IAttendanceRepo attendanceRepo, IEmployeeRepo employeeRepo)
        {
            this.payrollRepo = payrollRepo;
            this.mapper = mapper;
            this.attendanceRepo = attendanceRepo;
            this.employeeRepo = employeeRepo;
        }

        public Response<bool> Delete(int id)
        {
            try
            {
                var entity = payrollRepo.GetById(id);
                if (entity == null)
                    return new Response<bool>(false, "Payroll record not found", true);

                var success = payrollRepo.Delete(id);
                if (!success)
                    return new Response<bool>(false, "Failed to delete leave request", true);

                return new Response<bool>(true, null, false);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<bool> GenerateMonthlyPayroll(int employeeId, DateTime month)
        {
            try
            {

                var employee = employeeRepo.GetById(employeeId);
                if (employee == null)
                    return new Response<bool>(false, "Employee not found", true);

                //  تأكد من عدم تكرار صرف الراتب لنفس الموظف في نفس الشهر
                var existingPayroll = payrollRepo.GetAll(p => p.EmployeeId == employeeId &&
                                                               p.SalaryMonth.Month == month.Month &&
                                                               p.SalaryMonth.Year == month.Year)
                                                  .FirstOrDefault();
                if (existingPayroll != null)
                    return new Response<bool>(false, "Payroll for this month already exists", true);

                //   حساب الخصومات  
                // هنا نفترض وجود ميثود في الـ AttendanceRepo تحسب أيام الغياب
                var absentDays = attendanceRepo.GetAbsentDays(employeeId, month.Month, month.Year);
                decimal dayRate = employee.Salary / 30; // حساب قيمة اليوم
                decimal totalDeduction = absentDays * dayRate;

                // 4. بناء الـ Entity
                var payroll = new Payroll
                {
                    EmployeeId = employeeId,
                    SalaryMonth = new DateTime(month.Year, month.Month, 1),
                    BaseSalary = employee.Salary,
                    Bonus = 0, // يمكن تعديله لاحقاً في الـ Edit
                    Deduction = totalDeduction,
                    IsPaid = false,
                    Notes = absentDays > 0 ? $"Automatic deduction for {absentDays} absent days" : "Full attendance"
                };

                var success = payrollRepo.Add(payroll);
                return success
                    ? new Response<bool>(true, "Payroll generated successfully", false)
                    : new Response<bool>(false, "Failed to save payroll", true);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<List<PayrollListResponseDto>> GetAll()
        {
            try
            {

                var payrolls = payrollRepo.GetAll();


                var result = mapper.Map<List<PayrollListResponseDto>>(payrolls);

                return new Response<List<PayrollListResponseDto>>(result, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<PayrollListResponseDto>>(null, ex.Message, true);
            }
        }

        public Response<PayrollResponseDto> GetPayrollDetails(int id)
        {
            try
            {
                var payroll = payrollRepo.GetById(id);
                if (payroll == null)
                    return new Response<PayrollResponseDto>(null, "Payroll record not found", true);

                // تحويل السجل لـ ViewModel يحتوي على تفاصيل كاملة مثل اسم الموظف والراتب الصافي
                var result = mapper.Map<PayrollResponseDto>(payroll);

                return new Response<PayrollResponseDto>(result, null, false);
            }
            catch (Exception ex)
            {
                return new Response<PayrollResponseDto>(null, ex.Message, true);
            }
        }

        public Response<bool> MarkAsPaid(int id)
        {
            try
            {
                var payroll = payrollRepo.GetById(id);
                if (payroll == null)
                    return new Response<bool>(false, "Payroll record not found", true);

                if (payroll.IsPaid)
                    return new Response<bool>(false, "This payroll is already marked as paid", true);

                // تحديث الحالة وتاريخ الدفع الفعلي
                payroll.IsPaid = true;
                payroll.PaymentDate = DateTime.Now;

                var success = payrollRepo.Edit(payroll);

                return new Response<bool>(success, success ? "Payroll marked as paid successfully" : "Failed to update record", !success);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }
    }
}
