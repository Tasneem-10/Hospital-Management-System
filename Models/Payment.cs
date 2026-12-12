namespace AutomatedPatientDoctorSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int PatientId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public Patient Patient { get; set; } = null!;
    }
}