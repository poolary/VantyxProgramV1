using ECommerce.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Model.Payment
{
    public class PaymentModel 
    {
        public Guid Id { get; set; }
        public Guid PayerId { get; set; }
        public Guid SellerId { get; set; }
        public Guid OrderId { get; set; }
        public string? TransactionId { get; set; }
        
        public string PayerEmail { get; set; }
        public string PayerName { get; set; }
        public string SellerEmail { get; set; }
        public string SellerName { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt {  get; set; }
        public string ExternalReference { get; set; }
        public byte Installment { get; set; }
        public string Currency { get; set; } //Moeda de pagamento.. BRL
        public decimal InstallmentAmount { get; set; }
        public string Gateway {  get; set; }
        public DateTimeOffset? ApprovedAt {  get; set; }
        public string? FailureReason { get; set; }
        public decimal RefundedAmount { get; set; }
        public PaymentType PaymentType { get; set; }
        public decimal TotalAmount {  get; set; }
        public DateTimeOffset PaymentDate { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
