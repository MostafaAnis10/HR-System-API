
namespace HR_System.BLL.Service.Implementation
{
    public class PositionService : IPositionService
    {
        private readonly IPositionRepo positionRepo;
        private readonly IMapper mapper;

        public PositionService(IPositionRepo positionRepo ,IMapper mapper)
        {
            this.positionRepo = positionRepo;
            this.mapper = mapper;
        }
        public Response<PositionResponseDto> CreatePosition(CreatePositionRequestDto model)
        {
            try
            {
                var position = new Position(model.Title, model.DefaultSalary);
                // saving to Database
                var result = positionRepo.Add(position);
                if (result)
                {
                    var map = mapper.Map<PositionResponseDto>(position);
                    return new Response<PositionResponseDto>(map ,null, false);
                }


                return new Response<PositionResponseDto>(null, "There was a problem saving data in CreatePosition", true);
            }
            catch (Exception ex)
            {
                return new Response<PositionResponseDto>(null, ex.Message, true);
            }
        }

        public Response<PositionResponseDto> EditPosition(UpdatePositionRequestDto model)
        {
            try
            {
                var position = positionRepo.GetById(model.Id);
                
                if (position == null)
                    return new Response<PositionResponseDto>(null, "Position Not Found", true);


                position.Title = model.Title;
                position.DefaultSalary = model.DefaultSalary;

                var result = positionRepo.Edit(position);

                if (result)
                {
                    var map = mapper.Map<PositionResponseDto>(position);
                    return new Response<PositionResponseDto>(map, null, false);
                }

                return new Response<PositionResponseDto>(null, "Failed to update database", true);
            }
            catch (Exception ex)
            {
                return new Response<PositionResponseDto>(null, ex.Message, true);
            }
        }

        public Response<List<PositionListResponseDto>> GetAllPositions()
        {
            try
            {
                var result = positionRepo.GetAll();

                var mapp = mapper.Map<List<PositionListResponseDto>>(result);

                return new Response<List<PositionListResponseDto>>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<PositionListResponseDto>>(null, ex.Message, true);
            }
        }

        public Response<PositionResponseDto> GetPositionById(int id)
        {
            try
            {
                var result = positionRepo.GetById(id);
                var mapp = mapper.Map<PositionResponseDto>(result);
                if (result != null)
                    return new Response<PositionResponseDto>(mapp, null, false);

                return new Response<PositionResponseDto>(mapp, "Failed To Update Position", true);


            }
            catch (Exception ex)
            {
                return new Response<PositionResponseDto>(null, ex.Message, true);
            }
        }

        public Response<bool> ToggleStatus(int id)
        {
            try
            {

                var result = positionRepo.Delete(id);

                if (result)
                    return new Response<bool>(true, null, false);

                return new Response<bool>(false, "Failed to delete position", true);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }
    }
}
