namespace Hospital_Project.Models
{
    public class AppointmentRow
    {
        public AppointmentRow(Patient patient, AppointmentInfo appointment)
        {
            Patient = patient;
            Appointment = appointment;
        }

        public Patient Patient { get; }
        public AppointmentInfo Appointment { get; }
    }
}
