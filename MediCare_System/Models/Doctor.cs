using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare_System.Models
{
    [Index(nameof(Name) , IsUnique = true)]
    public class Doctor
    {

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Specialization { get; set; }
        [Required]
        [Range(0 , int.MaxValue)]
        public int ExperienceYears { get; set; }
        public IEnumerable<Appointment> appointments { get; set; }
        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

    }
}
