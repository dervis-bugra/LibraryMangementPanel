using System.ComponentModel.DataAnnotations;

namespace Library.WebUI.Models.Account
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }

        public string Surname { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email {  get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
