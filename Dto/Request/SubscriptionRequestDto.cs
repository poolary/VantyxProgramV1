namespace ECommerce.Dto.Request
{
    public class SubscriptionRequestDto
    {
        public DateTimeOffset AssinatedAt { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTimeOffset ExpiresIn { get; set; }
    }
}
