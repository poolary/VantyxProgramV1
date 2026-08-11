using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Identity
{
    public class UserSubscriptionModel
    {
        [Key]
        public Guid UserId { get; set; }

        public DateTimeOffset? FirstSubscriptionAt { get; init; }
        public DateTimeOffset? ResubscriptionAt { get; set; }
        public DateTimeOffset? SubscriptionEndAt { get; set; }
        public DateTimeOffset? CancellationDate { get; set; }
        public DateTimeOffset? SubscriberFor { get; set; }
    }
}
