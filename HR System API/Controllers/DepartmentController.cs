using HR_System.BLL.DTOs.Department.Request;
using HR_System.BLL.Service.Abstraction;
using HR_System.BLL.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [HttpPost]
        public IActionResult Create (CreateDepartmentRequestDto model)
        {
            var response = departmentService.CreateDepartment(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut]
        public IActionResult Update(UpdateDepartmentRequestDto model)
        {
            var response = departmentService.EditDepartment(model);
            if (response.IsHaveErrorOrNo) return BadRequest(response);
            return Ok(response);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var response = departmentService.ToggleStatus(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            var response = departmentService.GetDepartmentById(id);
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("GetAllDepartments")]
        public IActionResult GetAll()
        {
            var response = departmentService.GetAllDepartments();
            if (response.IsHaveErrorOrNo)
                return BadRequest(response);

            return Ok(response);
        }


    }
}
