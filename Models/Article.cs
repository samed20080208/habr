using System.ComponentModel.DataAnnotations;

namespace habr.Models
{
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlıq yazılmalıdır")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Məzmun boş ola bilməz")]
        public string Content { get; set; }

        public string Author { get; set; }

        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}