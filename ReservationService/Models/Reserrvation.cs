namespace ReservationService.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public string ClientEmail { get; set; } = string.Empty;

        public int ResourceId { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; } = "Pending";
    }
}