using Hospital_Project.Interfaces;
using Hospital_Project.Models;
using Hospital_Project.Repositories;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    // Keeps the same simple static methods the UI already uses,
    // but the real work is done by the repositories.
    public static class DataService
    {
        // The UI sets this, so warnings from the libraries can be shown on the console.
        public static Action<string>? OnWarning;

        private static readonly IPatientRepository patientRepository = new PatientRepository();
        private static readonly IHistoryRepository historyRepository = new HistoryRepository();
        private static readonly IStaffRepository staffRepository = new StaffRepository();

        internal static void Warn(string message) => OnWarning?.Invoke(message);

        // keeps the damaged file as a copy, so the program can continue with empty data
        internal static void HandleDamagedFile(string path)
        {
            File.Move(path, $"{path}.damaged-{DateTime.Now:yyyyMMdd_HHmmss}", true);
            Warn(T("A data file was damaged. A copy was saved and the program continues with empty data."));
        }

        // ---------- patients ----------

        public static Task<List<Patient>> LoadPatientsAsync()
            => patientRepository.GetAllAsync();

        public static Task SavePatientsAsync(List<Patient> patients)
            => patientRepository.SaveAllAsync(patients);

        // ---------- doctor balances ----------

        public static Task LoadDoctorBalancesAsync(List<Doctor> doctors)
            => staffRepository.LoadBalancesAsync(doctors);

        public static Task SaveDoctorBalancesAsync(List<Doctor> doctors)
            => staffRepository.SaveBalancesAsync(doctors);

        // ---------- admin + doctor passwords ----------

        public static Task LoadStaffPasswordsAsync(Admin admin, List<Doctor> doctors)
            => staffRepository.LoadPasswordsAsync(admin, doctors);

        public static Task SaveStaffPasswordsAsync(Admin admin, List<Doctor> doctors)
            => staffRepository.SavePasswordsAsync(admin, doctors);

        // ---------- appointment history ----------

        public static Task<List<Appointment>> LoadHistoryAsync()
            => historyRepository.GetAllAsync();

        public static Task AppendHistoryAsync(List<Appointment> newRecords)
            => historyRepository.AddRangeAsync(newRecords);

        // ---------- backup ----------

        public static async Task<string> BackupAsync()
        {
            string folder = Path.Combine(FileService.BackupFolder, DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            string[] sources =
            [
                FileService.PatientsPath,
                FileService.DoctorsPath,
                FileService.StaffPath,
                FileService.HistoryPath
            ];

            foreach (string source in sources)
            {
                string? content = await FileService.ReadAsync(source);

                if (content is not null)
                    await FileService.WriteAsync(Path.Combine(folder, Path.GetFileName(source)), content);
            }

            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
