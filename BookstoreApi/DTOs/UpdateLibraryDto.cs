using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.DTOs
{
    public class UpdateLibraryDto
    {
        [StringLength(200, MinimumLength = 1)]
        public string? Name { get; set; }

        [StringLength(300, MinimumLength = 1)]
        public string? Address { get; set; }

        [StringLength(100, MinimumLength = 1)]
        public string? City { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }
    }
}
