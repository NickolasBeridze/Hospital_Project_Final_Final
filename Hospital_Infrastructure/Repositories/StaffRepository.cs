using Hospital_Project.Enums;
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

        internal class DoctorRecord
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string PN { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public Doctor_ENUMS Specialize { get; set; }
            public int Expertise { get; set; }
        }

        public async Task<List<Doctor>> LoadAddedDoctorsAsync()
        {
            string? content = await FileService.ReadAsync(FileService.AddedDoctorsPath);
            List<Doctor> result = new();

            if (string.IsNullOrWhiteSpace(content))
                return result;

            try
            {
                List<DoctorRecord>? records = JsonHelper.Deserialize<List<DoctorRecord>>(content);

                if (records is null)
                    return result;

                foreach (DoctorRecord record in records)
                {
                    if (record.Id <= Doctor.LastBuiltInId
                        || string.IsNullOrWhiteSpace(record.Email)
                        || result.Any(d => d.Id == record.Id
                            || d.Email.Equals(record.Email, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    result.Add(new StaffDoctor(record.Id, record.FullName, record.Email, record.PN,
                        record.Password, record.Specialize, record.Expertise));
                }
            }
            catch (JsonException)
            {
                DataService.HandleDamagedFile(FileService.AddedDoctorsPath);
            }

            return result;
        }

        public async Task SaveAddedDoctorsAsync(List<Doctor> doctors)
        {
            List<DoctorRecord> records = doctors
                .Where(d => d.Id > Doctor.LastBuiltInId)
                .Select(d => new DoctorRecord
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    Email = d.Email,
                    PN = d.PN,
                    Password = d.Password,
                    Specialize = d.Specialize,
                    Expertise = d.Expertise
                })
                .ToList();

            await FileService.WriteAsync(FileService.AddedDoctorsPath, JsonHelper.Serialize(records));
        }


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
