using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.DTOs
{
    public class CreateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100, MinimumLength = 1)]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required")]
        [RegularExpression(@"^[\d-]{10,17}$", ErrorMessage = "Invalid ISBN format")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 9999, ErrorMessage = "Invalid publication year")]
        public int PublicationYear { get; set; }

        [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "LibraryId is required")]
        public int LibraryId { get; set; }
    }
}
