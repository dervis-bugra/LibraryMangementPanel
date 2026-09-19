namespace Library.WebUI.Models.Account
{
    public class ApiTokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
