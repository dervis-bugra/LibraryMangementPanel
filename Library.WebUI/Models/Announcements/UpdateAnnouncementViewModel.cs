namespace Library.WebUI.Models.Announcements
{
    public class UpdateAnnouncementViewModel
    {
        public int AnnouncementID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
