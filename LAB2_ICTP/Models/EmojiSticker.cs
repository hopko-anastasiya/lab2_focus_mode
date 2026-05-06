namespace LAB2_ICTP.Models
{
    public class EmojiSticker
    {
        public int Id { get; set; }
        public string EmojiCode { get; set; } = string.Empty;
        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public int ZIndex { get; set; }

        public int ProjectId { get; set; }
        public virtual Project? Project { get; set; }
    }
}
