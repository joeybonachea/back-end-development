using System.Text;

namespace Lecture4.Models
{
 public class Item
{
    public string name;
    public float price;
    public string desc;
    public Item (string name_, float price_, string desc_)
        {


            name = name_;
            price = price_;
            desc = desc_;
        }
 
        
}
}