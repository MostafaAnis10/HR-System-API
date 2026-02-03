namespace HR_System.BLL.DTOs.Account.Response
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpireOn { get; set; }

        public string Email { get; set; }
        public string Role { get; set; }
    }
}
