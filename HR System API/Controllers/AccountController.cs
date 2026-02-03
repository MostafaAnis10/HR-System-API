using HR_System.BLL.DTOs.Account.Request;
using HR_System.BLL.DTOs.Account.Response;
using HR_System.DAL.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using NuGet.Common;
using System.Composition;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HR_System_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._roleManager = roleManager;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            
            if (dto.Password != dto.ConfirmPassword)
                return BadRequest("Passwords do not match");

            
            var user = new ApplicationUser
            {
                UserName = dto.FullName,
                Email = dto.Email,
                JoinedDate = DateTime.Now, 
                EmployeeId = Guid.NewGuid().ToString().Substring(0, 8)
            };

           
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
               
                if (await _roleManager.RoleExistsAsync("Employee"))
                {
                    await _userManager.AddToRoleAsync(user, "Employee");
                }

                return Ok(new { message = "User Created Successfully", userId = user.Id });
            }

            
            return BadRequest(result.Errors);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
           
            var user = await _userManager.FindByEmailAsync(dto.Email);

            
            if (user != null && await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                
                var userRoles = await _userManager.GetRolesAsync(user);

                #region Define Claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                
                foreach (var role in userRoles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
                #endregion

                #region Generate Token
                
                string secretKey = "ThisIsMyVerySecureAndLongSecretKeyForHRSystem2026";
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "localhost:7219", 
                    audience: "localhost:5000",
                    claims: claims,
                    expires: DateTime.Now.AddHours(3),
                    signingCredentials: creds
                );

                var stringToken = new JwtSecurityTokenHandler().WriteToken(token);
                #endregion

                var response = new AuthResponseDto
                {
                    Token = stringToken,
                    Email = user.Email,
                    Role = userRoles.FirstOrDefault() ?? "No Role", 
                    ExpireOn = token.ValidTo
                };

                return Ok(response);
            }

            
            return Unauthorized(new { message = "Invalid Email or Password" });
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            
            await _signInManager.SignOutAsync();

            return Ok(new { message = "Logged out successfully and token is now invalid on client side" });
        }

    }
}
