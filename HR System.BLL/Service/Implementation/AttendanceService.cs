using HR_System.BLL.DTOs.Attendance.Request;
using HR_System.BLL.DTOs.Attendance.Response;

namespace HR_System.BLL.Service.Implementation
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepo attendanceRepo;
        private readonly IMapper mapper;

        public AttendanceService(IAttendanceRepo attendanceRepo,IMapper mapper)
        {
            this.attendanceRepo = attendanceRepo;
            this.mapper = mapper;
        }

        
        public Response<AttendanceResponseDto> CheckIn(CreateAttendanceRequestDto dto)
        {
            try
            {
                // منع الحضور مرتين في نفس اليوم
                var today = DateTime.Now.Date;

                var exists = attendanceRepo.GetAll(a => a.EmployeeId == dto.EmployeeId && a.AttendanceDate == today).Any();

                if (exists)
                    return new Response<AttendanceResponseDto>( null, "Employee already checked in today", true);

                var entity = new AttendanceRecord(  dto.CheckIn ?? DateTime.Now,  null, dto.AttendanceDate, dto.EmployeeId );

                var added = attendanceRepo.Add(entity);

                if (!added)
                    return new Response<AttendanceResponseDto>(null,"Failed to check in", true);

                var result = mapper.Map<AttendanceResponseDto>(entity);

                return new Response<AttendanceResponseDto>(result,null, false);
            }
            catch (Exception ex)
            {
                return new Response<AttendanceResponseDto>(null,ex.Message,true);

            }

        }

        public Response<AttendanceResponseDto> CheckOut(CheckOutRequestDto dto)
        {
            try
            {
                var today = DateTime.Now.Date;
                
                var record = attendanceRepo.GetAll(a => a.EmployeeId == dto.AttendanceId
                                                    && a.AttendanceDate == today
                                                    && a.CheckOut == null).FirstOrDefault();

                if (record == null)
                    return new Response<AttendanceResponseDto>(null, "No check-in record found for today or employee already checked out", true);

               
                record.CheckOut = DateTime.Now;

                var updated = attendanceRepo.Edit(record);
                if (!updated)
                    return new Response<AttendanceResponseDto>(null, "Failed to update check-out", true);

                var result = mapper.Map<AttendanceResponseDto>(record);
                return new Response<AttendanceResponseDto>(result, "Checked out successfully", false);
            }
            catch (Exception ex)
            {
                return new Response<AttendanceResponseDto>(null, ex.Message, true);
            }
        }

        public Response<int> GetAbsentDays(int employeeId, int month, int year)
        {
            try
            {
                
                int daysInMonth = DateTime.DaysInMonth(year, month);

                
                int attendanceCount = attendanceRepo.GetAll(a => a.EmployeeId == employeeId
                                                            && a.AttendanceDate.Month == month
                                                            && a.AttendanceDate.Year == year).Count();

                //  الغياب = إجمالي الأيام - الحضور 
                int absentDays = daysInMonth - attendanceCount;

                return new Response<int>(absentDays, null, false);
            }
            catch (Exception ex)
            {
                return new Response<int>(0, ex.Message, true);
            }
        }

        public Response<List<AttendanceListResponseDto>> GetAll(int? employeeId)
        {
            try
            {
                var result = attendanceRepo.GetAll();
                var mapp = mapper.Map<List<AttendanceListResponseDto>>(result);
                return new Response<List<AttendanceListResponseDto>>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<AttendanceListResponseDto>>(null, ex.Message, true);
            }
        }

        public Response<AttendanceResponseDto> GetById(int id)
        {
            try
            {
                var result = attendanceRepo.GetById(id);
                if (result == null)
                    return new Response<AttendanceResponseDto>(null, "Not Found", true);

                var mapp = mapper.Map<AttendanceResponseDto>(result);
                return new Response<AttendanceResponseDto>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<AttendanceResponseDto>(null, ex.Message, true);
            }
        }
    }
}
