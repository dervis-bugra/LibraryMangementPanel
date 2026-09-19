namespace Library.WebUI.Models.Borrows
{
    public class BorrowViewModel
    {
        public int BorrowId { get; set; }
        public string BookTitle { get; set; } = string.Empty; 
        public string MemberFullName { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

    }
}
