namespace Library.WebUI.Models.Books
{
    public class BookViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PageCount { get; set; }
        public int PublishYear { get; set; }
        public string? CoverImage { get; set; }
        public string? Summary { get; set; }

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }
}
