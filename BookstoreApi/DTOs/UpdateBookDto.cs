using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.DTOs
{
    public class UpdateBookDto
    {
        [StringLength(200, MinimumLength = 1)]
        public string? Title { get; set; }

        [StringLength(100, MinimumLength = 1)]
        public string? Author { get; set; }

        [RegularExpression(@"^[\d-]{10,17}$", ErrorMessage = "Invalid ISBN format")]
        public string? ISBN { get; set; }

        [Range(1000, 9999, ErrorMessage = "Invalid publication year")]
        public int? PublicationYear { get; set; }

        [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10000")]
        public decimal? Price { get; set; }

        public int? LibraryId { get; set; }
    }
}
