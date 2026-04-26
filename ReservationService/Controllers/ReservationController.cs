using Microsoft.AspNetCore.Mvc;
using ReservationService.Data;
using ReservationService.Models;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Json;

namespace ReservationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly ReservationDbContext _context;
        private readonly HttpClient _http;

        public ReservationController(ReservationDbContext context, IHttpClientFactory factory)
        {
            _context = context;
            _http = factory.CreateClient();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Reservations.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var res = _context.Reservations.Find(id);
            if (res == null) return NotFound();

            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            var resourceResponse = await _http.GetAsync($"https://localhost:7182/api/Resources/{reservation.ResourceId}");

            if (!resourceResponse.IsSuccessStatusCode)
                return BadRequest("Resource not found");

            reservation.Status = "Confirmed";

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            var paymentResponse = await _http.PostAsJsonAsync(
                "https://localhost:7253/api/Payment",
                new
                {
                    reservationId = reservation.Id,
                    amount = 20.0
                }
            );

            if (!paymentResponse.IsSuccessStatusCode)
                return StatusCode(500, "Payment failed");

            await _http.PostAsJsonAsync("https://localhost:7298/api/Notification", new
            {
                Email = reservation.ClientEmail,
                Message = $"Reservation confirmed for resource {reservation.ResourceId}"
            });

            return CreatedAtAction(nameof(Get), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Reservation updated)
        {
            var res = _context.Reservations.Find(id);
            if (res == null) return NotFound();

            res.ClientEmail = updated.ClientEmail;
            res.ResourceId = updated.ResourceId;
            res.Date = updated.Date;
            res.Status = updated.Status;

            _context.SaveChanges();

            return Ok(res);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var res = _context.Reservations.Find(id);
            if (res == null) return NotFound();

            _context.Reservations.Remove(res);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}