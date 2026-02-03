
namespace HR_System.BLL.DTOs.Roles.Request
{
    public class AssignRoleRequestDto
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public string RoleName { get; set; }
    }
}
