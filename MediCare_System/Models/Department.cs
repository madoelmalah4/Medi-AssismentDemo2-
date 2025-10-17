using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MediCare_System.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Department
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string ? HeadOfDepartment { get; set; }
        public IEnumerable<Doctor> doctors { get; set; }
    }
}
