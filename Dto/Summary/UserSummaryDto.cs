using ECommerce.Enums;

namespace ECommerce.Dto.Summary
{
    public class UserSummaryDto
    {
        public Guid? Id { get; set; }
        public string? Firstname { get; init; }
        public string? Lastname { get; init; }
        public string? Username { get; init; }
    }
}
