using ECommerce.Dto.Summary;
using ECommerce.Model.Identity;

namespace ECommerce.Dto.Response
{
    public class LoginResponseDto
    {
        public string AccessToken { get; init; }
        public string RefreshToken { get; init; }
        public TimeSpan ExpiresAt {  get; init; }
        public UserSummaryDto User { get; init; }
        
    }
}
