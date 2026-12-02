using Hospital_Project.Enums;

namespace Hospital_Project.Models
{
    // An active appointment stored inside a patient.
    public class AppointmentInfo
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public decimal Hours { get; set; }
        public decimal Cost { get; set; }
        public bool IsPaid { get; set; }
        public DateTime ScheduledAt { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}
