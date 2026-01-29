using System;
using System.ComponentModel.DataAnnotations;

namespace PCM.Web.Models
{
    public class News
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsPinned { get; set; }

        public string? AuthorId { get; set; }
        
        public ApplicationUser? Author { get; set; }
    }
}
