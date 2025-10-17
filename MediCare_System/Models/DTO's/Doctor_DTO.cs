using System.ComponentModel.DataAnnotations;

namespace MediCare_System.Models.DTO_s
{
    public class Doctor_DTO_Get
    {

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Specialization { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int ExperienceYears { get; set; }
    }


}
