using System.Text;

namespace Hospital_Project.Services
{
    public static class FileService
    {
        public static string DataFolder { get; } = ResolveDataFolder();

        public static string PatientsPath => Path.Combine(DataFolder, "patients.json");
        public static string DoctorsPath => Path.Combine(DataFolder, "doctors.json");
        public static string StaffPath => Path.Combine(DataFolder, "staff.json");
        public static string MailPasswordPath => Path.Combine(DataFolder, "mail_password.txt");
        public static string AddedDoctorsPath => Path.Combine(DataFolder, "added_doctors.json");
        public static string HistoryPath => Path.Combine(DataFolder, "history.json");
        public static string LogPath => Path.Combine(DataFolder, "hospital.log");
        public static string BackupFolder => Path.Combine(DataFolder, "Backups");

        private static string ResolveDataFolder()
        {
            DirectoryInfo? directory = new(AppContext.BaseDirectory);

            while (directory is not null)
            {
                string project = Path.Combine(directory.FullName, "Hospital_Infrastructure", "Hospital_Infrastructure.csproj");

                if (File.Exists(project))
                    return Path.Combine(directory.FullName, "Hospital_Infrastructure", "Data_Files");

                directory = directory.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, "Data_Files");
        }

        public static async Task<string?> ReadAsync(string path)
        {
            if (!File.Exists(path))
                return null;

            using StreamReader reader = new(path, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        public static async Task WriteAsync(string path, string content)
        {
            string? folder = Path.GetDirectoryName(path);

            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            string temp = path + ".tmp";

            using (StreamWriter writer = new(temp, false, new UTF8Encoding(false)))
            {
                await writer.WriteAsync(content);
            }

            File.Move(temp, path, true);
        }
    }
}
