public class GuestUser: User
{
    public GuestUser(string name_, string email_): base(name_,email_)
    {   
    }
    public override void DescribeRole()
    {
        Console.WriteLine("Overrides user.cs, except you're a guest!");
    }
}