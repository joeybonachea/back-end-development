using System.Diagnostics.Contracts;
class Student
{
    public float averGrade=0.0f;
    int userInput=0;
    static void Main()
    {

        Student program_ = new Student();
        program_.averGrade = 100.0f;
        
        Console.WriteLine("Enter 0 to compile grade, 1 to submit assignment:");
        int userInput = int.Parse(Console.ReadLine());
        switch (userInput)
        {
            case 0:
                program_.compileGrade();
            break;
            case 1:
                program_.submitAssignment();
            break;
            default:
            break;
        }
    }
}