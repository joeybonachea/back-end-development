public class BaseEntity
{
    public int ID {get; set;}
    public DateTime createTime {get; set;}
    public DateTime updateTime {get; set;}
    
    public BaseEntity()
    {
        createTime = DateTime.Now;
        updateTime = DateTime.Now;

    }
    public virtual void DescribeRole()
    {
        Console.WriteLine("My stomach hurts!");
    }
}