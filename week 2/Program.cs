using Microsoft.VisualBasic;

class Program
{
    static void Main()
    {
        int userInput = 0;
        Console.WriteLine("Welcome to RBC! 0 to deposit, 1 to withdraw, 2 to send money.");
         userInput = int.Parse(Console.ReadLine());
          
            float savingsAccount = 17.0f;
            float otherAccount = 0.0f;
            float floatAmount = 0.0f;   

            switch(userInput)
            {
                case 0:
                    Console.WriteLine("Enter amount to deposit to account. Current balance is:" + savingsAccount);
                    floatAmount = float.Parse(Console.ReadLine());
                    savingsAccount += floatAmount;
                    Console.WriteLine("You have added money to your savings account.Your new balance is:" + savingsAccount);
                    break;
                case 1:
                    Console.WriteLine("Enter amount to withdraw from account. Current balance is:" + savingsAccount);
                    floatAmount = float.Parse(Console.ReadLine());
                    savingsAccount -= floatAmount;
                    if (savingsAccount <= floatAmount)
                    {
                        Console.WriteLine("Welcome to overdraft! You owe us:" + savingsAccount);
                    }
                    break;


                case 2:
                    Console.WriteLine("Enter amount to send to another account. Current balance is:" + savingsAccount);
                    floatAmount = float.Parse(Console.ReadLine());
                    savingsAccount -= floatAmount;
                    otherAccount += floatAmount;
                    
                    if (savingsAccount <= floatAmount)
                    {
                        Console.WriteLine("You do not have the funds for this transaction. You owe us:" + savingsAccount);
                    }
                    Console.WriteLine("You have sent money to another account. Your new balance is:" + savingsAccount);
                    break;

                default:
                    Console.WriteLine("Current account balance:" + savingsAccount);
                    break;
            }
    
        Console.WriteLine("Thanks for doing business with us!");
    }
}