namespace AbstractInterfaceTask.Models;

public class Manager:Employee
{
    public Employee[] Teams = new Employee[3];

    public void AddToTeam(Employee emp)
    {
        Employee[] newTeams = new Employee[Teams.Length + 1];
        for (int i = 0; i < Teams.Length; i++)
        {
            newTeams[i] = Teams[i];
        }
        newTeams[newTeams.Length - 1] = emp;
        Teams = newTeams;
    }
}