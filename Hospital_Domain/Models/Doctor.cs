using Hospital_Project.Enums;

namespace Hospital_Project.Models
{
    public abstract class Doctor : User
    {
        public const int LastBuiltInId = 7;

        protected Doctor(int id, string fullName, string email, string pn,
            string password, Doctor_ENUMS specialize, int expertise)
        {
            Id = id;
            FullName = fullName;
            Email = email;
            PN = pn;
            Password = password;
            Specialize = specialize;
            Expertise = expertise;
        }

        public Doctor_ENUMS Specialize { get; }
        public int Expertise { get; }
        public decimal Balance { get; set; }

        public abstract decimal ConsultationFee { get; }

        public abstract decimal CalculatePrice(Patient patient);
    }
}
