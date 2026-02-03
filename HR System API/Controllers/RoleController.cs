using HR_System.BLL.DTOs.Roles.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleRequestDto roleDto)
        {
            
            var roleExists = await roleManager.RoleExistsAsync(roleDto.RoleName);

            if (!roleExists)
            {
                var role = new IdentityRole() { Name = roleDto.RoleName };
                var result = await roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                   
                    return Ok(new { message = "Role created successfully" });
                }

                return BadRequest(result.Errors);
            }

            return BadRequest(new { message = "Role already exists" });
        }
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var roles = roleManager.Roles.ToList();
            
            return Ok(roles);
        }
    }
}
