using HR_System.BLL.DTOs.Attendance.Request;
using HR_System.BLL.Service.Abstraction;
using HR_System.BLL.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }

        [HttpPost("check-in")]
        public IActionResult CheckIn(CreateAttendanceRequestDto model)
        {
            var response = attendanceService.CheckIn(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("check-out")]
        public IActionResult CheckOut(CheckOutRequestDto model)
        {
            var response = attendanceService.CheckOut(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAll(int? id)
        {
            var response = attendanceService.GetAll(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var response = attendanceService.GetById(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("absent-days/{employeeId}")]
        public IActionResult GetAbsentDays(int id, int month,  int year)
        {
            var response = attendanceService.GetAbsentDays(id , month , year);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }
    }
}
