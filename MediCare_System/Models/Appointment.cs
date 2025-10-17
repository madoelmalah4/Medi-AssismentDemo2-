using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare_System.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        [Required]
        public DateTime Date {  get; set; }
        public string Status { get; set; }
        [Range(0 , int.MaxValue)]
        public decimal Fee { get; set; }
        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public Doctor Doctor { get; set; }
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

    }
}
