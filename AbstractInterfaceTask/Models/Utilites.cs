namespace AbstractInterfaceTask.Models;

public static class Utilites
{
    public static int CalculateDuration(Project project)
    {
        return (int)(project.EndDate - project.StartDate).Days;
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        Console.WriteLine("Employee info");
        Console.WriteLine($"Name:{employee.GetFullName()}");
        Console.WriteLine($"Salary:{employee.Salary}");
        Console.WriteLine($"Bonus:{employee.CalculateBonus()}");
    }
}