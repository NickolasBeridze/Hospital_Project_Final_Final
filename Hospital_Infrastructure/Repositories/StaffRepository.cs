using Hospital_Project.Helpers;
using Hospital_Project.Interfaces;
using Hospital_Project.Models;
using Hospital_Project.Services;
using System.Text.Json;

namespace Hospital_Project.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        internal class StaffData
        {
            public string AdminPassword { get; set; } = string.Empty;
            public Dictionary<int, string> DoctorPasswords { get; set; } = new();
        }

        // ---------- doctor balances ----------

        public async Task LoadBalancesAsync(List<Doctor> doctors)
        {
            string? content = await FileService.ReadAsync(FileService.DoctorsPath);

            if (string.IsNullOrWhiteSpace(content))
                return;

            try
            {
                Dictionary<int, decimal>? balances = JsonHelper.Deserialize<Dictionary<int, decimal>>(content);

                if (balances is null)
                    return;

                foreach (Doctor doctor in doctors)
                {
                    if (balances.TryGetValue(doctor.Id, out decimal balance))
                        doctor.Balance = balance;
                }
            }
            catch (JsonException)
            {
                DataService.HandleDamagedFile(FileService.DoctorsPath);
            }
        }

        public async Task SaveBalancesAsync(List<Doctor> doctors)
        {
            Dictionary<int, decimal> balances = doctors.ToDictionary(d => d.Id, d => d.Balance);
            await FileService.WriteAsync(FileService.DoctorsPath, JsonHelper.Serialize(balances));
        }

        // ---------- admin + doctor passwords ----------

        public async Task LoadPasswordsAsync(Admin admin, List<Doctor> doctors)
        {
            string? content = await FileService.ReadAsync(FileService.StaffPath);

            if (string.IsNullOrWhiteSpace(content))
                return;

            try
            {
                StaffData? data = JsonHelper.Deserialize<StaffData>(content);

                if (data is null)
                    return;

                if (!string.IsNullOrWhiteSpace(data.AdminPassword))
                    admin.Password = data.AdminPassword;

                foreach (Doctor doctor in doctors)
                {
                    if (data.DoctorPasswords.TryGetValue(doctor.Id, out string? password)
                        && !string.IsNullOrWhiteSpace(password))
                        doctor.Password = password;
                }
            }
            catch (JsonException)
            {
                DataService.HandleDamagedFile(FileService.StaffPath);
            }
        }

        public async Task SavePasswordsAsync(Admin admin, List<Doctor> doctors)
        {
            StaffData data = new()
            {
                AdminPassword = admin.Password,
                DoctorPasswords = doctors.ToDictionary(d => d.Id, d => d.Password)
            };

            await FileService.WriteAsync(FileService.StaffPath, JsonHelper.Serialize(data));
        }
    }
}
