using eUseControl.Domain.Entities.User;
using System.ComponentModel.DataAnnotations;


namespace eUseControl.Domain.Entities.User
{
    public class UserData
    {
        public int Id { get; set;  }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        public UserRole Role { get; set;  } = UserRole.User;


    }
     
}
