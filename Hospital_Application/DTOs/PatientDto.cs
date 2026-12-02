using Hospital_Project.Enums;

namespace Hospital_Project.DTOs
{
    // What the UI may show about a patient (no password, no PIN).
    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PN { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public string Insurance { get; set; } = string.Empty;
        public Blood_Type_ENUMS BloodType { get; set; }
        public decimal Balance { get; set; }
        public decimal PendingBill { get; set; }
    }
}
