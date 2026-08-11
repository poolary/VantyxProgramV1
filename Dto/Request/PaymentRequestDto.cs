using ECommerce.Enums;

namespace ECommerce.Dto.Request;

public class PaymentRequestDto 
{
    public PaymentType PaymentType { get; set; }
    public int Installments { get; set; }
}

