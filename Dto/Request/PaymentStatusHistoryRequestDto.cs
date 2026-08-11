using ECommerce.Enums;

namespace ECommerce.Dto.Request
{
    public class PaymentStatusHistoryRequestDto
    {
        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        public PaymentStatus StatusPayment { get; set; }
        public string TaxInvoice { get; init; }
    }
}