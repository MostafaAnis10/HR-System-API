using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.DTOs.Account.Request
{
    public class RegisterRequestDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
