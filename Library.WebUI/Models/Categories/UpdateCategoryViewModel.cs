namespace Library.WebUI.Models.Categories
{
    public class UpdateCategoryViewModel
    {
        public int CategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
    }
}
