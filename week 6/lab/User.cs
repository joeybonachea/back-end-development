public class User : BaseEntity
{
    public string name {
        get {return name;} 
        set {name = value;}
        }
    public string email
        {
        get {return email;} 
        set {email = value;}
        }
    public static int userCount = 0;

    public User(string name_, string email_)
    {
        name = name_;
        email = email_;
        id  = userCount;
        userCount++;
    }
    public override void DescribeRole()
    {
        Console.WriteLine ("I have replaced the previous text here that was in BaseEntity.cs! Yippee!");
    }
}