using System.ComponentModel.DataAnnotations;

namespace eUseControl.Domain.Entities.Doctor

{

    public class DoctorData
    {
        public int Id { get; set;  }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Specialty { get; set; } = string.Empty;


    }
}

































