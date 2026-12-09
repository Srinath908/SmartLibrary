using System.ComponentModel.DataAnnotations;

namespace IdentityDemoAPp.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required, StringLength(200)] public string Title { get; set; } = "";
        [Required, StringLength(150)] public string Author { get; set; } = "";
        public string? ISBN { get; set; }
        public string? Category { get; set; }
        [Range(1, 1000)] public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;
    }
}
