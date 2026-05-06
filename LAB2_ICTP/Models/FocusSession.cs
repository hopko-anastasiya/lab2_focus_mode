namespace LAB2_ICTP.Models
{
    public class FocusSession
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Summary { get; set; }

        public int ProjectId { get; set; }
        public virtual Project? Project { get; set; }
    }
}
