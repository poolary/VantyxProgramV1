using ECommerce.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Identity
{
    public class UserAccountStatusModel
    {
        [Key]
        public Guid UserId { get; set; }
        public UserStatus UserStatus { get; set; }

        public DateTimeOffset? LastLoginAt { get; set; }
        public DateTimeOffset? OfflineTime { get; set; }

        public string? SuspensionReason { get; set; }
        public string? BanReason { get; set; }
        public byte? SuspensionCount { get; set; }
        public DateTimeOffset? SuspensionEndDate { get; set; }
    }
}
