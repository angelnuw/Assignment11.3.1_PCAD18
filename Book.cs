using System.ComponentModel.DataAnnotations;

namespace Assignment11._3._1.Models
{
    public class Book
    {
        [Key]
        [MaxLength(13)]
        public string ISBN { get; set; } = "";

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [Required, MaxLength(60)]
        public string Author { get; set; } = "";

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
