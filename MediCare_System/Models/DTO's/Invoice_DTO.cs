namespace MediCare_System.Models.DTO_s
{
    public class Invoice_DTO_Get
    {
        public int Id { get; set; }
        public int TotalAmount { get; set; }
        public DateTime DateIssued { get; set; }
        public string PatientName { get; set; }
    }
}
