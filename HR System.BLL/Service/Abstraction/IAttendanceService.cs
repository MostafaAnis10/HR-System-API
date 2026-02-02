using HR_System.BLL.DTOs.Attendance.Request;
using HR_System.BLL.DTOs.Attendance.Response;

namespace HR_System.BLL.Service.Abstraction
{
    public interface IAttendanceService
    {
        Response<AttendanceResponseDto> CheckIn(CreateAttendanceRequestDto dto);

        Response<AttendanceResponseDto> CheckOut(CheckOutRequestDto dto);

        Response<List<AttendanceListResponseDto>> GetAll(int? employeeId);

        Response<int> GetAbsentDays(int employeeId, int month, int year);

        Response<AttendanceResponseDto> GetById(int id);
    }
}
