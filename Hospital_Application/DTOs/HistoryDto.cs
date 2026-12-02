using Hospital_Project.Enums;

namespace Hospital_Project.DTOs
{
    // One row of the appointment history table.
    public class HistoryDto
    {
        public string DoctorName { get; set; } = string.Empty;
        public string Disease { get; set; } = string.Empty;
        public decimal Hours { get; set; }
        public decimal Payment { get; set; }
        public AppointmentStatus Status { get; set; }
        public bool IsPaid { get; set; }
        public DateTime ScheduledAt { get; set; }
        public DateTime History { get; set; }
    }
}
