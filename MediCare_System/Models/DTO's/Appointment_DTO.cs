using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare_System.Models.DTO_s
{
    public class Appointment_DTO_Get
    {
        [Required]
        public DateTime Date { get; set; }
        public string Status { get; set; }
        [Range(0, int.MaxValue)]
        public decimal Fee { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }

    }
}
