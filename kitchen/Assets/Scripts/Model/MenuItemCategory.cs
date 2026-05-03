namespace Database.Model
{
    public class MenuItemCategory
    {
        public int id { get; set; }
        public string name { get; set; }
        public MenuItem menuItems { get; set; }
    }
}