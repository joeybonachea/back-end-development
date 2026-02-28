public class AdminUser: User
{
    public AdminUser(string name_, string email_): base(name_,email_)
    {   
    }
    public override void DescribeRole()
    {
        Console.WriteLine("Overrides user.cs!");
    }
}