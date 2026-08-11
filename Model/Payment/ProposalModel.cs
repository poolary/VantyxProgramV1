using ECommerce.Model.Identity;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Payment
{
    public class ProposalModel
    {
        [Key]
        public Guid Id { get; init; }

        public Guid DeveloperId { get; set; }
        public Guid ClientId { get; init; }

        public decimal FinalAmount { get; set; }

        public DateOnly ExpectedDeliveryDate { get; set; }
        public int SupportDaysAfterDelivery { get; set; }
    }
}
