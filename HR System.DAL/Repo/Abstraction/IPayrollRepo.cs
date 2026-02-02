using System.Linq.Expressions;

namespace HR_System.DAL.Repo.Abstraction
{
    public interface IPayrollRepo
    {
        //Command
        bool Add(Payroll payroll);
        bool Edit(Payroll payroll);
        bool Delete(int id);

        //Quary
        Payroll GetById(int id);
        List<Payroll> GetAll(Expression<Func<Payroll, bool>>? Filter = null);
    }
}
