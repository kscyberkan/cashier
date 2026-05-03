namespace Database.Model
{
    public class User
    {
        public string id { get; set; }
        public string username { get; set; }
        public Order[] order { get; set; }
    }
}