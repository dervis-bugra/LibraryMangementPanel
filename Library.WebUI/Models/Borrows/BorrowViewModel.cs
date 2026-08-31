namespace Library.WebUI.Models.Borrows
{
    public class BorrowViewModel
    {
        public int BorrowId { get; set; }
        public string BookTitle { get; set; } 
        public string MemberFullName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

    }
}
