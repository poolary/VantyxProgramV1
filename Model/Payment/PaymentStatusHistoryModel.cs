using ECommerce.Enums;

namespace ECommerce.Model.Payment
{
    public class PaymentStatusHistoryModel
    {
        public Guid Id { get; set; }
        public Guid SubscriptionId { get; set; }
        public Guid ServiceId { get; set; }
        public decimal Amout { get; set; }
        public DateOnly SubscriptionAssinateed { get; set; }
        public DateOnly ServicePayedIn { get; set; }
        public PaymentStatus Status { get; set; }
    }
}