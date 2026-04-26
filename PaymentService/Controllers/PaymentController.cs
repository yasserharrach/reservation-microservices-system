using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        [HttpPost]
        public IActionResult Pay(PaymentRequest request)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(request.Amount * 100),
                Currency = "cad",
                PaymentMethodTypes = new List<string> { "card" }
            };

            var service = new PaymentIntentService();
            var intent = service.Create(options);

            return Ok(new
            {
                paymentId = intent.Id,
                clientSecret = intent.ClientSecret,
                status = intent.Status
            });
        }
    }

    public class PaymentRequest
    {
        public int ReservationId { get; set; }
        public decimal Amount { get; set; }
    }
}