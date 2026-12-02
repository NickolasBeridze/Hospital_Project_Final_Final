using Hospital_Project.Interfaces;
using Hospital_Project.Models;
using Hospital_Project.Services;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Repositories
{
    public class PatientRepository : JsonRepository<Patient>, IPatientRepository
    {
        public PatientRepository() : base(FileService.PatientsPath)
        {
        }

        public override async Task<List<Patient>> GetAllAsync()
        {
            List<Patient> loaded = await base.GetAllAsync();
            List<Patient> valid = new();
            int problems = 0;

            foreach (Patient patient in loaded)
            {
                bool invalid = patient is null
                    || patient.Id <= 0
                    || string.IsNullOrWhiteSpace(patient.Email)
                    || valid.Any(v => v.Id == patient.Id
                        || v.Email.Equals(patient.Email, StringComparison.OrdinalIgnoreCase));

                if (invalid)
                {
                    problems++;
                    continue;
                }

                if (patient!.Appointments is null)
                {
                    patient.Appointments = new List<AppointmentInfo>();
                    problems++;
                }

                valid.Add(patient);
            }

            if (problems > 0)
                DataService.Warn($"{T("Some patient records were invalid and were skipped or fixed:")} {problems}");

            return valid;
        }
    }
}
