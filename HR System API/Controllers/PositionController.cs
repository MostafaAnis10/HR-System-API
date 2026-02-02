using HR_System.BLL.DTOs.Position.Request;
using HR_System.BLL.Service.Abstraction;
using HR_System.BLL.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly IPositionService positionService;

        public PositionController(IPositionService positionService)
        {
            this.positionService = positionService;
        }

        [HttpPost]
        public IActionResult Create(CreatePositionRequestDto model)
        {
            var response = positionService.CreatePosition(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut]
        public IActionResult Update(UpdatePositionRequestDto model)
        {
            var response = positionService.EditPosition(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var response = positionService.ToggleStatus(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            var response = positionService.GetPositionById(id);
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("GetAllpositions")]
        public IActionResult GetAll()
        {
            var response = positionService.GetAllPositions();
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
