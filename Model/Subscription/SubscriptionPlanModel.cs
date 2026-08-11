using ECommerce.Enums;

namespace ECommerce.Model.Subscription
{
    public class SubscriptionPlanModel
    {
        public Guid Id { get; set; }
        public PartyTeam SubscriptType { get; set; }
        //public PlanType Plan { get; set; } //basic, pro, advanced
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime Expiry { get; set; }
        public decimal Amount { get; set; }
    }
}
