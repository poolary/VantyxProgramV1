using ECommerce.Enums;

namespace ECommerce.Dto.Request
{
    public class LoginRequestDto
    {
       public string Email { get; set; }
       public string Password { get; set; }
    }
}