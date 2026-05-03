using Database.Model;

public class UserPay
{
    public int id { get; set; }
    public double amount { get; set; }
    public int userId { get; set; }
    public User user { get; set; }
}
