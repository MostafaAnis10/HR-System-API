namespace HR_System.BLL.Service.Abstraction
{
    public interface IPositionService
    {
        Response<List<PositionListResponseDto>> GetAllPositions();
        Response<PositionResponseDto> EditPosition(UpdatePositionRequestDto model);
        Response<PositionResponseDto> CreatePosition(CreatePositionRequestDto model);
        Response<PositionResponseDto> GetPositionById(int id);
        Response<bool> ToggleStatus(int id);
    }
}
