using Microsoft.AspNetCore.Mvc;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        [HttpPost]
        public IActionResult SendNotification(NotificationRequest request)
        {
            Console.WriteLine($"Notification envoyée à {request.Email}: {request.Message}");

            return Ok(new
            {
                message = "Notification envoyée (simulation)"
            });
        }
    }

    public class NotificationRequest
    {
        public string Email { get; set; }
        public string Message { get; set; }
    }
}