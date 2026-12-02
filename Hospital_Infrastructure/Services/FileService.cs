using System.Text;

namespace Hospital_Project.Services
{
    public static class FileService
    {
        public static string DataFolder { get; } = Path.Combine(AppContext.BaseDirectory, "Data");

        public static string PatientsPath => Path.Combine(DataFolder, "patients.json");
        public static string DoctorsPath => Path.Combine(DataFolder, "doctors.json");
        public static string StaffPath => Path.Combine(DataFolder, "staff.json");
        public static string HistoryPath => Path.Combine(DataFolder, "history.json");
        public static string LogPath => Path.Combine(DataFolder, "hospital.log");
        public static string BackupFolder => Path.Combine(DataFolder, "Backups");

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

            // write to a temporary file first, so a crash cannot leave a half-written data file
            string temp = path + ".tmp";

            using (StreamWriter writer = new(temp, false, new UTF8Encoding(false)))
            {
                await writer.WriteAsync(content);
            }

            File.Move(temp, path, true);
        }
    }
}
