namespace Library.WebUI.Models.Members
{
    public class MemberViewModel
    {
        public int MemberID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
