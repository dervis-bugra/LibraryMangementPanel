namespace Library.WebUI.Models.Announcements
{
    public class AddAnnouncementViewModel
    {
      
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
