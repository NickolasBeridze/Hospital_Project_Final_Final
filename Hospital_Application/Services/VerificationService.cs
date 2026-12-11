using Hospital_Project.Exceptions;
using Hospital_Project.Interfaces;
using System.Security.Cryptography;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Services
{
    public static class VerificationService
    {
        public const int MaxAttempts = 3;
        public const int ValidMinutes = 10;

        private class PendingCode
        {
            public string Code { get; init; } = string.Empty;
            public DateTime ExpiresAt { get; init; }
            public int Attempts { get; set; }
        }

        private static readonly IEmailSender sender = new EmailSender();
        private static readonly Dictionary<string, PendingCode> pending = new();

        private static string Key(string email) => email.Trim().ToLowerInvariant();

        public static bool IsPending(string email) => pending.ContainsKey(Key(email));

        public static async Task SendCodeAsync(string email)
        {
            string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            string body = $"{T("Your verification code is:")} {code}\n" +
                          $"{T("The code is valid for")} {ValidMinutes} {T("minutes.")}";

            await sender.SendAsync(email.Trim(), T("Hospital verification code"), body);

            pending[Key(email)] = new PendingCode
            {
                Code = code,
                ExpiresAt = DateTime.Now.AddMinutes(ValidMinutes)
            };
        }

        public static void Verify(string email, string code)
        {
            string key = Key(email);

            if (!pending.TryGetValue(key, out PendingCode? entry))
                throw Exception_Class.Verification_Not_Requested();

            if (entry.ExpiresAt < DateTime.Now)
            {
                pending.Remove(key);
                throw Exception_Class.Verification_Code_Expired();
            }

            if (entry.Code != code.Trim())
            {
                entry.Attempts++;

                if (entry.Attempts >= MaxAttempts)
                {
                    pending.Remove(key);
                    throw Exception_Class.Verification_Too_Many_Attempts();
                }

                throw Exception_Class.Verification_Code_Invalid(MaxAttempts - entry.Attempts);
            }

            pending.Remove(key);
        }
    }
}
