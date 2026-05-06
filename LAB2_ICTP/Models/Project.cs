namespace LAB2_ICTP.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public virtual ICollection<StickyNote> StickyNotes { get; set; } = new List<StickyNote>();
        public virtual ICollection<EmojiSticker> EmojiStickers { get; set; } = new List<EmojiSticker>();
        public virtual ICollection<FocusSession> Sessions { get; set; } = new List<FocusSession>();
    }
}
