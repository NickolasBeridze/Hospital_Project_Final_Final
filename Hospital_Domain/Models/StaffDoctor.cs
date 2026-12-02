using Hospital_Project.Enums;

namespace Hospital_Project.Models
{
    public class StaffDoctor : Doctor
    {
        public StaffDoctor(int id, string fullName, string email, string pn,
            string password, Doctor_ENUMS specialize, int expertise)
            : base(id, fullName, email, pn, password, specialize, expertise)
        {
        }

        public override decimal ConsultationFee
            => decimal.Round(BaseFee() + Expertise * 2m, 2);

        public override decimal CalculatePrice(Patient patient)
            => decimal.Round(ConsultationFee * patient.Consultation_Time, 2);

        private decimal BaseFee() => Specialize switch
        {
            Doctor_ENUMS.GENERAL_DOCTOR => 40m,
            Doctor_ENUMS.PEDIATRICIAN => 50m,
            Doctor_ENUMS.DENTIST => 55m,
            Doctor_ENUMS.DERMATOLOGIST => 60m,
            Doctor_ENUMS.NEUROLOGIST => 80m,
            Doctor_ENUMS.CARDIOLOGIST => 90m,
            Doctor_ENUMS.SURGEON => 120m,
            _ => 40m
        };
    }
}
