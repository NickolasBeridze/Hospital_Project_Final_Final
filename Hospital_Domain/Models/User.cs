namespace Hospital_Project.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PN { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
