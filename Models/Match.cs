using System;
using System.ComponentModel.DataAnnotations;

namespace PCM.Web.Models
{
    public class Match
    {
        public int Id { get; set; }

        public DateTime MatchDate { get; set; } = DateTime.Now;

        public bool IsRanked { get; set; }

        public int? CourtId { get; set; }
        public Court? Court { get; set; }

        public string? Description { get; set; }

        public string? WinnerId { get; set; }
        public ApplicationUser? Winner { get; set; }

        public string? LoserId { get; set; }
        public ApplicationUser? Loser { get; set; }

        public string? ResultSummary { get; set; }
    }
}
