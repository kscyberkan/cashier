namespace Database.Model
{
    public enum OrderStatus
    {
        pending,
        served,
        cancel
    }

    public class Order
    {
        public int id { get; set; }
        public int menuId { get; set; }
        public int userId { get; set; }
        public OrderStatus status { get; set; }
        public MenuItem menuItem { get; set; }
        public User user { get; set; }
    }
}
