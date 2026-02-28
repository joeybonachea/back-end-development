public class AppointmentMan
{
    public List<Client> clientList;

    public AppointmentMan()
    {
        clientList = new List<Client>();
    }

    public void CreateNewClient (string newName_, int ID_)
    {
        Client temp = new Client(ID_, newName_);
        clientList.Add(temp);
    }
    public void CreateAppointment (Client client_)
    {
        Appointment temp = new Appointment(client_);
        appointList.Add(temp);
    }
    public void ListAppointments(){
        Client user1 = new Client(1,"Steve");
        Client user2 = new Client(2,"Bob");
        Client user3 = new Client(3, "Anna");
    }
    public appointmentSchedule ListSchedule(){
        appointmentSchedule temp = new appointmentSchedule();
        }
}