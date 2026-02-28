using System.Runtime.Intrinsics.X86;

class Program
{
    static void Main()
    {

        Program program_ = new Program();  
        ListSchedule = new appointmentSchedule();
        foreach (var client in program_.appMan.clientList)
        {
            Console.WriteLine($"{client.ID}) {client.name} {appointment.date} \n");
        }

    }
    

    private AppointmentMan appMan;
    private appointmentSchedule ListSchedule;
}