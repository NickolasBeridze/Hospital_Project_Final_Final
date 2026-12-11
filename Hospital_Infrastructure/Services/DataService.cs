using Hospital_Project.Interfaces;
using Hospital_Project.Models;
using Hospital_Project.Repositories;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    
    public static class DataService
    {
        
        public static Action<string>? OnWarning;

        private static readonly IPatientRepository patientRepository = new PatientRepository();
        private static readonly IHistoryRepository historyRepository = new HistoryRepository();
        private static readonly IStaffRepository staffRepository = new StaffRepository();

        internal static void Warn(string message) => OnWarning?.Invoke(message);

        
        internal static void HandleDamagedFile(string path)
        {
            File.Move(path, $"{path}.damaged-{DateTime.Now:yyyyMMdd_HHmmss}", true);
            Warn(T("A data file was damaged. A copy was saved and the program continues with empty data."));
        }

        

        public static Task<List<Patient>> LoadPatientsAsync()
            => patientRepository.GetAllAsync();

        public static Task SavePatientsAsync(List<Patient> patients)
            => patientRepository.SaveAllAsync(patients);

        public static Task<List<Doctor>> LoadAddedDoctorsAsync()
            => staffRepository.LoadAddedDoctorsAsync();

        public static Task SaveAddedDoctorsAsync(List<Doctor> doctors)
            => staffRepository.SaveAddedDoctorsAsync(doctors);

        

        public static Task LoadDoctorBalancesAsync(List<Doctor> doctors)
            => staffRepository.LoadBalancesAsync(doctors);

        public static Task SaveDoctorBalancesAsync(List<Doctor> doctors)
            => staffRepository.SaveBalancesAsync(doctors);

       

        public static Task LoadStaffPasswordsAsync(Admin admin, List<Doctor> doctors)
            => staffRepository.LoadPasswordsAsync(admin, doctors);

        public static Task SaveStaffPasswordsAsync(Admin admin, List<Doctor> doctors)
            => staffRepository.SavePasswordsAsync(admin, doctors);

        

        public static Task<List<Appointment>> LoadHistoryAsync()
            => historyRepository.GetAllAsync();

        public static Task AppendHistoryAsync(List<Appointment> newRecords)
            => historyRepository.AddRangeAsync(newRecords);



        public static async Task<string> BackupAsync()
        {
            string folder = Path.Combine(FileService.BackupFolder, DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            string[] sources =
            [
                FileService.PatientsPath,
                FileService.DoctorsPath,
                FileService.StaffPath,
                FileService.AddedDoctorsPath,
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
