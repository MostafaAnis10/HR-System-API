using System.ComponentModel.DataAnnotations;

namespace HR_System.BLL.DTOs.Department.Request
{
    public class CreateDepartmentRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
