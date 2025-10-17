using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare_System.Models
{
    public class Invoice
    {

        public int Id { get; set; }
        public int TotalAmount { get; set; }
        public DateTime DateIssued { get; set; }
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

    }
}
