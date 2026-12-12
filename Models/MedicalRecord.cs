namespace AutomatedPatientDoctorSystem.Models
{
    public class MedicalRecord
    {
        public int MedicalRecordId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string Diagnosis { get; set; } = string.Empty;

        public string Treatment { get; set; } = string.Empty;

        public DateTime RecordDate { get; set; }

        public Patient Patient { get; set; } = null!;

        public Doctor Doctor { get; set; } = null!;
    }
}