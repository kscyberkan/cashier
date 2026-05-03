namespace Database.Model
{
    public class MenuItem
    {
        public int id { get; set; }
        public string name { get; set; }
        public int categoryId { get; set; }
        public string image { get; set; }
        public string detail { get; set; }
        public MenuItemCategory category { get; set; }
        public Order order { get; set; }
        public double price { get; set; }
    }
}
