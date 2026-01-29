using System.ComponentModel.DataAnnotations;

namespace PCM.Web.Models
{
    public class Court
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
