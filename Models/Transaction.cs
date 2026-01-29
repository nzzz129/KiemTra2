using System;
using System.ComponentModel.DataAnnotations;

namespace PCM.Web.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        
        public Category? Category { get; set; }

        public string? CreatedByUserId { get; set; }
        
        public ApplicationUser? CreatedByUser { get; set; }
    }
}
