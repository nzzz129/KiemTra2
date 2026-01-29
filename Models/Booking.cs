using System;
using System.ComponentModel.DataAnnotations;

namespace PCM.Web.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int CourtId { get; set; }
        public Court? Court { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public string? Notes { get; set; }
    }
}
