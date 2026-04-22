using Ecommerce.Model;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs.UserDTOs
{
    public class RegisterationRequestDTOs
    {
        [Required]
        public string UserName { get; set; } = String.Empty;
        [Required]

        public string Email { get; set; } = String.Empty;
        [Required]
        public string? Password { get; set; } = string.Empty;
        [Required]
        [Compare("Password")]
        public string Confirm { get; set; } = String.Empty;
        [Required]
        public List<int>? Roleids {  get; set; }
       
    }
}
