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

        public static Exception_Class Invalid_Status_Change(AppointmentStatus from, AppointmentStatus to)
            => new($"{T("Invalid status change:")} {from} -> {to}");
    }
}
