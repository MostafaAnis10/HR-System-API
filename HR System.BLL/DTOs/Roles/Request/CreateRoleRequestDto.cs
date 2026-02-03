
namespace HR_System.BLL.DTOs.Roles.Request
{
    public class CreateRoleRequestDto
    {
        [Required(ErrorMessage = "Role Name is required")]
        public string RoleName { get; set; }
    }
}
