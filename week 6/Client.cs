public class Client
{
      
    public int ID{get; set;}
    public string Name{get; set;}
    public static int UserCount = 0;
    public Client(int ID_, string Name_)
    {
        ID = ID_;
        Name = Name_;
        UserCount++;
    }
}