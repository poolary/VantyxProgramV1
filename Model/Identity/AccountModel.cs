using Microsoft.AspNetCore.Identity;

namespace ECommerce.Model.Identity
{
    public class AccountModel : IdentityUser<Guid>
    {
        public Guid UserId { get; set; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow.ToLocalTime();
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
