using HR_System.BLL.Service.Abstraction;
using HR_System.BLL.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            this.payrollService = payrollService;
        }

        [HttpPost("generate")]
        public IActionResult GeneratePayroll(int id, DateTime month)
        {
            var response = payrollService.GenerateMonthlyPayroll(id , month);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllPayrolls()
        {
            var response = payrollService.GetAll();
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }
        [HttpGet("{id}")]
        public IActionResult GetPayrollById(int id)
        {
            var response = payrollService.GetPayrollDetails(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("mark-paid")]
        public IActionResult MarkAsPaid(int id)
        {
            var response = payrollService.MarkAsPaid(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePayroll(int id)
        {
            var response = payrollService.Delete(id);
            if (response.IsHaveErrorOrNo) return BadRequest(response);

            return Ok(response);
        }

    }
}
