using HR_System.BLL.DTOs.Leave.Request;
using HR_System.BLL.DTOs.Leave.Response;

namespace HR_System.BLL.Service.Abstraction
{
    public interface ILeaveRequestService
    {
        Response<List<LeaveRequestListDto>> GetAll();
        Response<LeaveRequestResponseDto> GetById(int id);
        Response<bool> Create(CreateLeaveRequestDto model);
        Response<bool> Update(int id, UpdateLeaveRequestDto model);
        Response<bool> Delete(int id);
        Response<bool> ChangeStatus(int id, string status);
    }
}
