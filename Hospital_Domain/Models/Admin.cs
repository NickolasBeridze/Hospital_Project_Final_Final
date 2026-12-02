namespace Hospital_Project.Models
{
    public class Admin : User
    {
        public const string DefaultEmail = "admin@hospital.com";
        public const string DefaultPassword = "Admin123";

        public Admin(string email, string password)
        {
            Id = 0;
            FullName = "Administrator";
            Email = email;
            Password = password;
        }
    }
}
