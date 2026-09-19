namespace Library.WebUI.Models.Announcements
{
    public class AddAnnouncementViewModel
    {
      
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
