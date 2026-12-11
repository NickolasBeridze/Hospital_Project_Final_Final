using Hospital_Project.Enums;
using Hospital_Project.Exceptions;
using Hospital_Project.Models;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    public static class StaffService
    {
        public const int MaxExpertise = 60;

        public static async Task<Doctor> ChangeUserRoleAsync(
            Patient patient,
            Doctor_ENUMS specialty,
            int expertise,
            List<Patient> patients,
            List<Doctor> doctors)
        {
            if (expertise < 0 || expertise > MaxExpertise)
                throw Exception_Class.Invalid_Expertise(MaxExpertise);

            if (patient.Appointments.Count > 0)
                throw Exception_Class.Patient_Has_Appointments();

            if (patient.PendingBill > 0)
                throw Exception_Class.Patient_Has_Unpaid_Bill();

            if (doctors.Any(d => d.Email.Equals(patient.Email, StringComparison.OrdinalIgnoreCase)))
                throw new Exception_Class(T("This email is reserved."));

            int newId = Math.Max(doctors.Max(d => d.Id), Doctor.LastBuiltInId) + 1;

            Doctor doctor = new StaffDoctor(
                newId, patient.FullName, patient.Email, patient.PN, patient.Password, specialty, expertise)
            {
                Balance = patient.Balance
            };

            int index = patients.IndexOf(patient);
            patients.Remove(patient);
            doctors.Add(doctor);

            try
            {
                await DataService.SaveAddedDoctorsAsync(doctors);
                await DataService.SaveDoctorBalancesAsync(doctors);
                await DataService.SavePatientsAsync(patients);
            }
            catch
            {
                doctors.Remove(doctor);
                patients.Insert(index, patient);
                throw;
            }

            return doctor;
        }
    }
}
