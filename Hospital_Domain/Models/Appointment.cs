using Hospital_Project.Enums;

namespace Hospital_Project.Models
{
    // A record in the appointment history (paid or cancelled appointments).
    public class Appointment
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public decimal Hours { get; set; }
        public decimal Payment { get; set; }
        public bool IsPaid { get; set; }
        public AppointmentStatus Status { get; set; }
        public DateTime ScheduledAt { get; set; }
        public DateTime History { get; set; }
    }
}
