namespace LAB2_ICTP.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public virtual UserSettings? Settings { get; set; }

        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
