using Hospital_Project.Enums;

namespace Hospital_Project.Models
{
    public class Patient : User
    {
        public string Pin { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public string Insurance { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public Blood_Type_ENUMS BloodType { get; set; }
        public decimal Balance { get; set; }
        public decimal PendingBill { get; set; }
        public decimal Consultation_Time { get; set; }
        public List<AppointmentInfo> Appointments { get; set; } = new();
    }
}
