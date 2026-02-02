using HR_System.DAL.Database;
using System.Linq.Expressions;

namespace HR_System.DAL.Repo.Implementation
{
    public class PayrollRepo : IPayrollRepo
    {
        private readonly HrDbContext hrDb;

        public PayrollRepo(HrDbContext hrDb)
        {
            this.hrDb = hrDb;
        }
        public bool Add(Payroll payroll)
        {
            try
            {
                var result = hrDb.payrolls.Add(payroll);
                hrDb.SaveChanges();
                if (result.Entity.Id > 0)
                    return true;
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var result = hrDb.payrolls.Find(id);
                if (result == null) return false;
                hrDb.Remove(result);
                hrDb.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(Payroll payroll)
        {
            try
            {
                var result = hrDb.payrolls.FirstOrDefault(e => e.Id == payroll.Id);
                if (result == null) return false;
                if (result != null)
                {
                    // تحديث البيانات المالية
                    result.EmployeeId = payroll.EmployeeId;
                    result.BaseSalary = payroll.BaseSalary;
                    result.Bonus = payroll.Bonus;
                    result.Deduction = payroll.Deduction;

                    // تحديث الحقول الجديدة
                    result.SalaryMonth = payroll.SalaryMonth;
                    result.PaymentDate = payroll.PaymentDate;
                    result.IsPaid = payroll.IsPaid;
                    result.Notes = payroll.Notes;


                    hrDb.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Payroll> GetAll(Expression<Func<Payroll, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = hrDb.payrolls.Include(x => x.Employee).Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = hrDb.payrolls.Include(x => x.Employee).ToList();
                    return result;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public Payroll GetById(int id)
        {
            try
            {
                var result = hrDb.payrolls.Include(e => e.Employee).FirstOrDefault(a => a.Id == id);
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
