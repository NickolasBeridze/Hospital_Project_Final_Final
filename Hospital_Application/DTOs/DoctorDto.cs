using Hospital_Project.Enums;

namespace Hospital_Project.DTOs
{
    // What the UI may show about a doctor (no password).
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PN { get; set; } = string.Empty;
        public Doctor_ENUMS Specialize { get; set; }
        public int Expertise { get; set; }
        public decimal ConsultationFee { get; set; }
        public decimal Balance { get; set; }
    }
}
