using HR_System.BLL.DTOs.Leave.Request;
using HR_System.BLL.Service.Abstraction;
using HR_System.BLL.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestService leaveRequestService;

        public LeaveRequestController(ILeaveRequestService leaveRequestService)
        {
            this.leaveRequestService = leaveRequestService;
        }

        [HttpPost]
        public IActionResult Create(CreateLeaveRequestDto model)
        {
            var response = leaveRequestService.Create(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var response = leaveRequestService.GetAll();
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("change-status")]
        public IActionResult ChangeStatus(int id, [FromQuery] string status)
        {
            var response = leaveRequestService.ChangeStatus(id , status);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }
    }
}
