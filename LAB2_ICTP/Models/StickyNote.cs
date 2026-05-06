namespace LAB2_ICTP.Models
{
    public class StickyNote
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Color { get; set; } = "#FFFF88";

        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public int ZIndex { get; set; }

        public int ProjectId { get; set; }
        public virtual Project? Project { get; set; }
    }
}
