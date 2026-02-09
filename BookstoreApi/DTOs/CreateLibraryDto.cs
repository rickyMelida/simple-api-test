using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.DTOs
{
    public class CreateLibraryDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(200, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(300, MinimumLength = 1)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 1)]
        public string City { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;
    }
}
