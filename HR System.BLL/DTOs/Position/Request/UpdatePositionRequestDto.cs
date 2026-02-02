using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Position.Request
{
    public class UpdatePositionRequestDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [Range(0, 100000)]
        public decimal DefaultSalary { get; set; }
    }
}
