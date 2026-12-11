using Hospital_Project.Exceptions;
using Hospital_Project.Interfaces;
using System.Net;
using System.Net.Mail;

namespace Hospital_Project.Services
{
    public class EmailSender : IEmailSender
    {
        public const string SenderAddress = "v29535161@gmail.com";
        public const string PasswordVariable = "HOSPITAL_MAIL_PASSWORD";
        private const string Host = "smtp.gmail.com";
        private const int Port = 587;

        public async Task SendAsync(string to, string subject, string body)
        {
            string? password = Environment.GetEnvironmentVariable(PasswordVariable);

            if (string.IsNullOrWhiteSpace(password))
                password = (await FileService.ReadAsync(FileService.MailPasswordPath))?.Trim();

            if (string.IsNullOrWhiteSpace(password))
                throw Exception_Class.Email_Not_Configured();

            try
            {
                using MailMessage message = new(SenderAddress, to, subject, body);
                using SmtpClient client = new(Host, Port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(SenderAddress, password.Replace(" ", string.Empty))
                };

                await client.SendMailAsync(message);
            }
            catch (SmtpException)
            {
                throw Exception_Class.Email_Send_Failed();
            }
            catch (FormatException)
            {
                throw Exception_Class.Email_Send_Failed();
            }
        }
    }
}
