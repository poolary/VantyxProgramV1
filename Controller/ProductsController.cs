using ECommerce.Dto.Request;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controller
{
    [ApiController]
    [Route("api/v1/payment")]
    public class ProductsController(PaymentService payment) : ControllerBase
    {
        [EndpointName("Payment_TEST")]
        [HttpGet]
        public async Task<IActionResult> teste([FromQuery] PaymentRequestDto dto)
        => await payment.RealizePayment(dto);
    }
}
