namespace Hospital_Project.Models
{
    // One table row: an appointment together with the patient who owns it.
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
