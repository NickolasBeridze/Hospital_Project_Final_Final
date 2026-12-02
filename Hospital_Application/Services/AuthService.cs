using Hospital_Project.Exceptions;
using Hospital_Project.Models;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    public static class AuthService
    {
        public const int MaxAttempts = 3;
        public const int LockSeconds = 30;

        private static readonly Dictionary<string, int> failedAttempts = new();
        private static readonly Dictionary<string, DateTime> lockedUntil = new();

        private static string Key(string email) => email.Trim().ToLowerInvariant();

        public static void EnsureNotLocked(string email)
        {
            string key = Key(email);

            if (!lockedUntil.TryGetValue(key, out DateTime until))
                return;

            if (until > DateTime.Now)
            {
                int seconds = (int)Math.Ceiling((until - DateTime.Now).TotalSeconds);
                throw new Exception_Class($"{T("Too many failed attempts. Try again in")} {seconds} {T("seconds.")}");
            }

            lockedUntil.Remove(key);
            failedAttempts.Remove(key);
        }

        public static User Login(string email, string password, Admin admin, List<Doctor> doctors, List<Patient> patients)
        {
            string key = Key(email);

            User? user = FindUser(email.Trim(), admin, doctors, patients);

            if (user is not null && user.Password == password)
            {
                failedAttempts.Remove(key);
                lockedUntil.Remove(key);
                return user;
            }

            throw RegisterFailure(key);
        }

        private static User? FindUser(string email, Admin admin, List<Doctor> doctors, List<Patient> patients)
        {
            if (admin.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                return admin;

            User? doctor = doctors.FirstOrDefault(d => d.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (doctor is not null)
                return doctor;

            return patients.FirstOrDefault(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        private static Exception_Class RegisterFailure(string key)
        {
            int count = failedAttempts.GetValueOrDefault(key) + 1;

            if (count >= MaxAttempts)
            {
                failedAttempts.Remove(key);
                lockedUntil[key] = DateTime.Now.AddSeconds(LockSeconds);

                return new Exception_Class($"{T("Too many failed attempts. Try again in")} {LockSeconds} {T("seconds.")}");
            }

            failedAttempts[key] = count;

            return new Exception_Class($"{T("Invalid email or password.")} {T("Attempts left:")} {MaxAttempts - count}");
        }
    }
}
