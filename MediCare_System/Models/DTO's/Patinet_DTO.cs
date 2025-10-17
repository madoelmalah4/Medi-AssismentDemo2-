using System.ComponentModel.DataAnnotations;

namespace MediCare_System.Models.DTO_s
{
    public class Patinet_DTO_Get
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
    }
}
