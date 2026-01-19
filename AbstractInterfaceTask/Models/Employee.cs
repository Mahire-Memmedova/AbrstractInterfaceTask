namespace AbstractInterfaceTask.Models;

public class Employee:Person, IWorkable
{
    public decimal Salary { get; set; }
    public decimal CalculateBonus()
    {
        return Salary + (Salary*0.1m);
    }

    public string WorkOnProject(Project project)
    {
        return project.Name + " "+project.StartDate.ToString()+" "+project.EndDate.ToString();
    }
}
