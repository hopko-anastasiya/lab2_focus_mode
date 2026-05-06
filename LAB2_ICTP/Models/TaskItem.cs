namespace LAB2_ICTP.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public int ZIndex { get; set; }

        public int ProjectId { get; set; }
        public virtual Project? Project { get; set; }
    }
}
