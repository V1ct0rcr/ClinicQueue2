using System.ComponentModel.DataAnnotations;

namespace eUseControl.Domain.Models.User
{
    public class UserLoginDto
    {
        [Required]
        public string Credential { get; set; } = string.Empty; 

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}