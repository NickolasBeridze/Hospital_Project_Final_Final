using Hospital_Project.Enums;

namespace Hospital_Project.DTOs
{
    // One row of an active-appointments table.
    public class AppointmentDto
    {
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public DateTime ScheduledAt { get; set; }
        public decimal Hours { get; set; }
        public decimal Cost { get; set; }
        public AppointmentStatus Status { get; set; }
        public bool IsPaid { get; set; }
    }
}
