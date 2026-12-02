using Hospital_Project.Enums;
using Hospital_Project.Exceptions;
using Hospital_Project.Models;
using System.Globalization;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    public static class AppointmentService
    {
        public const string TimeFormat = "yyyy-MM-dd HH:mm";

        public static string FormatTime(DateTime when)
            => when.ToString(TimeFormat, CultureInfo.InvariantCulture);

        // ---------- date checks ----------

        public static string? CheckDate(DateTime when)
        {
            if (when <= DateTime.Now)
                return T("The appointment date must be in the future.");

            if (when > DateTime.Now.AddYears(1))
                return T("The appointment cannot be more than one year ahead.");

            return null;
        }

        public static void ValidateDate(DateTime when)
        {
            string? error = CheckDate(when);

            if (error is not null)
                throw new Exception_Class(error);
        }

        // ---------- double booking ----------

        private static bool Overlaps(DateTime start, DateTime end, DateTime otherStart, decimal otherHours)
        {
            DateTime otherEnd = otherStart.AddHours((double)otherHours);
            return start < otherEnd && otherStart < end;
        }

        public static void EnsureNoConflict(
            List<Patient> patients,
            List<Appointment> history,
            int doctorId,
            int patientId,
            DateTime start,
            decimal hours,
            AppointmentInfo? ignore = null)
        {
            DateTime end = start.AddHours((double)hours);
            Exception_Class conflict = new(T("This time overlaps with another appointment of the doctor or the patient."));

            foreach (Patient patient in patients)
            {
                foreach (AppointmentInfo other in patient.Appointments)
                {
                    if (ReferenceEquals(other, ignore) || other.Status == AppointmentStatus.Cancelled)
                        continue;

                    if (other.DoctorId != doctorId && patient.Id != patientId)
                        continue;

                    if (Overlaps(start, end, other.ScheduledAt, other.Hours))
                        throw conflict;
                }
            }

            foreach (Appointment record in history)
            {
                if (record.Status == AppointmentStatus.Cancelled)
                    continue;

                if (record.DoctorId != doctorId && record.PatientId != patientId)
                    continue;

                if (Overlaps(start, end, record.ScheduledAt, record.Hours))
                    throw conflict;
            }
        }

        // ---------- status changes ----------

        public static List<AppointmentStatus> GetAllowedNext(AppointmentStatus status) => status switch
        {
            AppointmentStatus.Scheduled => new List<AppointmentStatus> { AppointmentStatus.Confirmed, AppointmentStatus.Cancelled },
            AppointmentStatus.Confirmed => new List<AppointmentStatus> { AppointmentStatus.Completed, AppointmentStatus.Cancelled },
            _ => new List<AppointmentStatus>()
        };

        public static void ChangeStatus(AppointmentInfo appointment, AppointmentStatus newStatus)
        {
            if (!GetAllowedNext(appointment.Status).Contains(newStatus))
                throw Exception_Class.Invalid_Status_Change(appointment.Status, newStatus);

            appointment.Status = newStatus;
        }

        // ---------- rows and history ----------

        public static List<AppointmentRow> GetRows(List<Patient> patients, Predicate<AppointmentInfo> match)
        {
            return patients
                .SelectMany(p => p.Appointments
                    .Where(a => match(a))
                    .Select(a => new AppointmentRow(p, a)))
                .OrderBy(r => r.Appointment.ScheduledAt)
                .ToList();
        }

        public static Appointment ToHistory(Patient patient, AppointmentInfo appointment, decimal payment, bool isPaid)
        {
            return new Appointment
            {
                PatientId = patient.Id,
                PatientName = patient.FullName,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.DoctorName,
                Disease = appointment.Disease,
                Hours = appointment.Hours,
                Payment = payment,
                IsPaid = isPaid,
                Status = appointment.Status,
                ScheduledAt = appointment.ScheduledAt,
                History = DateTime.Now
            };
        }

        // ---------- cancel ----------

        public static async Task CancelAsync(Patient patient, AppointmentInfo appointment, List<Patient> patients)
        {
            int index = patient.Appointments.IndexOf(appointment);

            if (index < 0)
                throw Exception_Class.Record_Not_Found(appointment.DoctorName);

            AppointmentStatus oldStatus = appointment.Status;
            decimal oldPending = patient.PendingBill;

            ChangeStatus(appointment, AppointmentStatus.Cancelled);

            Appointment record = ToHistory(patient, appointment, 0m, false);

            patient.Appointments.Remove(appointment);

            if (!appointment.IsPaid)
                patient.PendingBill = Math.Max(0m, patient.PendingBill - appointment.Cost);

            try
            {
                await DataService.SavePatientsAsync(patients);
                await DataService.AppendHistoryAsync(new List<Appointment> { record });
            }
            catch
            {
                appointment.Status = oldStatus;
                patient.PendingBill = oldPending;
                patient.Appointments.Insert(index, appointment);

                try
                {
                    await DataService.SavePatientsAsync(patients);
                }
                catch
                {
                    // the original error is the one that matters
                }

                throw;
            }
        }
    }
}
