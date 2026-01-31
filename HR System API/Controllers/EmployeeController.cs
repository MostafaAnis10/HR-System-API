using HR_System.BLL.DTOs.Employee.Request;
using HR_System.BLL.Service.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            this.employeeService = employeeService;
        }

        [HttpPost("Create")]
        public ActionResult Create(CreateEmployeeRequestDto model)
        {
            var response = employeeService.Create(model);
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("Update")]
        public IActionResult Update(UpdateEmployeeRequestDto model)
        {
            var response = employeeService.Update(model);
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("GetActiveEmployee")]
        public IActionResult GetActiveEmployee()
        {
            var response = employeeService.GetAllActive();
            if(response.IsHaveErrorOrNo)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpGet("GetById ")]
        public IActionResult GetById( int id )
        {
            var response = employeeService.GetById(id);
            if(response.IsHaveErrorOrNo)
                return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete ]
        public IActionResult Delete( int id )
        {
            var response = employeeService.ToggleStatus(id);
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);
            return Ok(response);
        }

    }
}
