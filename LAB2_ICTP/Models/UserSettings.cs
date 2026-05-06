namespace LAB2_ICTP.Models
{
    public class UserSettings
    {
        public int Id { get; set; }

        public int WorkDurationMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 10;
        public string? GlobalPlaylistUrl { get; set; }

        public int UserId { get; set; }
        public virtual User? User { get; set; }
    }
}
