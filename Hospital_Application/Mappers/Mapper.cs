using Hospital_Project.DTOs;
using Hospital_Project.Models;

namespace Hospital_Project.Mappers
{
    // Turns models into DTOs.
    public static class Mapper
    {
        public static PatientDto ToDto(Patient patient) => new()
        {
            Id = patient.Id,
            FullName = patient.FullName,
            Email = patient.Email,
            PN = patient.PN,
            Disease = patient.Disease,
            Insurance = patient.Insurance,
            BloodType = patient.BloodType,
            Balance = patient.Balance,
            PendingBill = patient.PendingBill
        };

        public static DoctorDto ToDto(Doctor doctor) => new()
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Email = doctor.Email,
            PN = doctor.PN,
            Specialize = doctor.Specialize,
            Expertise = doctor.Expertise,
            ConsultationFee = doctor.ConsultationFee,
            Balance = doctor.Balance
        };

        public static AppointmentDto ToDto(AppointmentRow row) => new()
        {
            PatientName = row.Patient.FullName,
            DoctorName = row.Appointment.DoctorName,
            Disease = row.Appointment.Disease,
            ScheduledAt = row.Appointment.ScheduledAt,
            Hours = row.Appointment.Hours,
            Cost = row.Appointment.Cost,
            Status = row.Appointment.Status,
            IsPaid = row.Appointment.IsPaid
        };

        public static HistoryDto ToDto(Appointment record) => new()
        {
            DoctorName = record.DoctorName,
            Disease = record.Disease,
            Hours = record.Hours,
            Payment = record.Payment,
            Status = record.Status,
            IsPaid = record.IsPaid,
            ScheduledAt = record.ScheduledAt,
            History = record.History
        };

        public static List<PatientDto> ToDtos(IEnumerable<Patient> patients)
            => patients.Select(p => ToDto(p)).ToList();

        public static List<DoctorDto> ToDtos(IEnumerable<Doctor> doctors)
            => doctors.Select(d => ToDto(d)).ToList();

        public static List<AppointmentDto> ToDtos(IEnumerable<AppointmentRow> rows)
            => rows.Select(r => ToDto(r)).ToList();

        public static List<HistoryDto> ToDtos(IEnumerable<Appointment> records)
            => records.Select(r => ToDto(r)).ToList();
    }
}
