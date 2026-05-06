using Microsoft.EntityFrameworkCore;

namespace LAB2_ICTP.Models
{
    public class LAB2Context : DbContext
    {
        public LAB2Context(DbContextOptions<LAB2Context> options) : base(options)
        {
        }
        public DbSet<Project> Projects { get; set; } = null!;
        public DbSet<TaskItem> TaskItems { get; set; } = null!;
        public DbSet<StickyNote> StickyNotes { get; set; } = null!;
        public DbSet<EmojiSticker> EmojiStickers { get; set; } = null!;
        public DbSet<FocusSession> FocusSessions { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
    }
}
