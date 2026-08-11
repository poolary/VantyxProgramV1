using ECommerce.Enums;

namespace ECommerce.Model.Subscription
{
    public class SubscriptionModel 
    {
        public Guid Id {  get; set; }
        public Guid CompanyId { get; set; }
        public Guid UserId { get; set; }
        public Guid PlanId { get; set; }
        public TimeSpan Cycle { get; set; }
        public DateTimeOffset SubscribedAt { get; set; }
        public DateTimeOffset NextBillingDate { get; set; }
        public string CardToken { get; set; }
        public string GatewaySubscriptionId { get; set; }
        //public SubscriptionStatus Status { get; set; }
        public DateTimeOffset? CanceledAt { get; set; }
    }
}
