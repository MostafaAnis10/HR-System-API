namespace HR_System.BLL.Service.Abstraction
{
    public interface IPayrollService
    {
        Response<bool> GenerateMonthlyPayroll(int employeeId, DateTime month);

        Response<PayrollResponseDto> GetPayrollDetails(int id);

        Response<List<PayrollListResponseDto>> GetAll();
        Response<bool> Delete(int id);

        //  لتغيير حالة الدفع
        Response<bool> MarkAsPaid(int id);
    }
}
