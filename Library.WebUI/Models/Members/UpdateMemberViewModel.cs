namespace Library.WebUI.Models.Members
{
    public class UpdateMemberViewModel
    {
        public int MemberID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
