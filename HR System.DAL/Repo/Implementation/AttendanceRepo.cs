using HR_System.DAL.Database;
using System.Linq.Expressions;

namespace HR_System.DAL.Repo.Implementation
{
    public class AttendanceRepo : IAttendanceRepo
    {
        private readonly HrDbContext hrDb;

        public AttendanceRepo(HrDbContext hrDb)
        {
            this.hrDb = hrDb;
        }
        public bool Add(AttendanceRecord attendance)
        {
            try
            {
                var result = hrDb.attendanceRecords.Add(attendance);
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
                var Attendance = GetById(id);
                if (Attendance == null) return false;

                hrDb.attendanceRecords.Remove(Attendance);
                hrDb.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(AttendanceRecord attendance)
        {
            try
            {
                var oldAttendance = hrDb.attendanceRecords.FirstOrDefault(a => a.Id == attendance.Id);

                if (oldAttendance != null)
                {
                    oldAttendance.AttendanceDate = attendance.AttendanceDate;
                    oldAttendance.CheckOut = attendance.CheckOut;
                    oldAttendance.CheckIn = attendance.CheckIn;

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

        public int GetAbsentDays(int employeeId, int month, int year)
        {
            // تحديد عدد أيام العمل في هذا الشهر مثلاً 30 يوم أو عدد أيام الشهر الفعلية
            int daysInMonth = DateTime.DaysInMonth(year, month);

            //  حساب عدد الأيام التي حضر فيها الموظف بالفعل من قاعدة البيانات
            int actualAttendanceDays = hrDb.attendanceRecords
                .Count(a => a.EmployeeId == employeeId &&
                            a.AttendanceDate.Month == month &&
                            a.AttendanceDate.Year == year);

            // الغياب = أيام الشهر - أيام الحضور
            
            int absentDays = daysInMonth - actualAttendanceDays;
            //if (absentDays < 0)
            //{
            //    return 0;
            //}
            //else
            //{
            //    return absentDays;
            //}
            return absentDays < 0 ? 0 : absentDays;
        }

        public List<AttendanceRecord> GetAll(Expression<Func<AttendanceRecord, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = hrDb.attendanceRecords.Include(e => e.Employee).Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = hrDb.attendanceRecords.Include(e => e.Employee).ToList();
                    return result;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public AttendanceRecord GetById(int id)
        {
            try
            {
                var result = hrDb.attendanceRecords.Include(e => e.Employee).FirstOrDefault(a => a.Id == id);
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
