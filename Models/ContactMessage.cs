using System.ComponentModel.DataAnnotations;

namespace AlfaChemMVC.Models
{
    public class ContactMessage
    {
        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(80)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Please enter your phone number")]
        [RegularExpression(@"^[0-9+\-\s()]{7,15}$", ErrorMessage = "Enter a valid phone number")]
        public string Phone { get; set; } = "";

        [StringLength(120)]
        public string? Company { get; set; }

        [Required(ErrorMessage = "Please write your message")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message should be 10 to 1000 characters")]
        public string Message { get; set; } = "";
    }
}
