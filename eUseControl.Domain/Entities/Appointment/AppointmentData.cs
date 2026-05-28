using System.ComponentModel.DataAnnotations;

namespace eUseControl.Domain.Entities.Appointment
{
    public class AppointmentData
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }  

        public int PatientId { get; set; }  

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = "Pending";

        
        public DoctorData Doctor { get; set; } = null!;
    }
}