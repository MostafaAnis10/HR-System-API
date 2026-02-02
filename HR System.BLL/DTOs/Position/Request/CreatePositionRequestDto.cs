namespace HR_System.BLL.DTOs.Position.Request
{
    public class CreatePositionRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [Range(0, 100000)]
        public decimal DefaultSalary { get; set; }
    }
}
