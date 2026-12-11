using Hospital_Project.Enums;
using static Hospital_Project.Helpers.Localization;

namespace Hospital_Project.Exceptions
{
    public class Exception_Class : Exception
    {
        public Exception_Class(string message) : base(message)
        {
        }

        public static Exception_Class Password_Empty()
            => new(T("Password cannot be empty."));

        public static Exception_Class Invalid_Quantity_Of_Characters()
            => new(T("Password must be at least 6 characters long."));

        public static Exception_Class Password_Same_As_Current()
            => new(T("The new password must be different from the current password."));

        public static Exception_Class Passwords_Do_Not_Match()
            => new(T("The new password and confirmation do not match."));

        public static Exception_Class Duplicate_Id(int id)
            => new($"{T("A record with this ID already exists:")} {id}");

        public static Exception_Class Record_Not_Found(string what)
            => new($"{T("Record not found:")} {what}");

        public static Exception_Class Invalid_Amount(string message)
            => new(message);

        public static Exception_Class Patient_Has_Appointments()
            => new(T("This patient has active appointments."));

        public static Exception_Class Patient_Has_Unpaid_Bill()
            => new(T("This patient has an unpaid bill."));

        public static Exception_Class Invalid_Expertise(int max)
            => new($"{T("Years of experience must be between 0 and")} {max}.");

        public static Exception_Class Verification_Not_Requested()
            => new(T("No verification code was requested for this email."));

        public static Exception_Class Verification_Code_Expired()
            => new(T("The verification code has expired. Please register again."));

        public static Exception_Class Verification_Too_Many_Attempts()
            => new(T("Too many wrong codes. Please register again."));

        public static Exception_Class Verification_Code_Invalid(int attemptsLeft)
            => new($"{T("Invalid verification code.")} {T("Attempts left:")} {attemptsLeft}");

        public static Exception_Class Email_Not_Configured()
            => new(T("Email sending is not configured. Put the app password in Data_Files/mail_password.txt."));

        public static Exception_Class Email_Send_Failed()
            => new(T("The verification email could not be sent. Check the email address and the internet connection."));

        public static Exception_Class Invalid_Status_Change(AppointmentStatus from, AppointmentStatus to)
            => new($"{T("Invalid status change:")} {from} -> {to}");
    }
}
