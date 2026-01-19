using AbstractInterfaceTask.Models;
//
Employee[] employees = new Employee[]
{
    new Employee { Id = 1, FirstName = "John", LastName = "Doe", Salary = 1000 },
    new Employee { Id = 2, FirstName = "Jane", LastName = "Loe", Salary = 3000 },
    new Employee { Id = 3, FirstName = "John", LastName = "Doe", Salary = 2000 },
    new Employee { Id = 4, FirstName = "Jane", LastName = "Doe", Salary = 3200 },
};
// Employee employee = new Employee();
//     employee.Id = 1;
//     employee.FirstName = "Mahire";
//     employee.LastName = "Memmedova";
//     employee.Salary = 1000;
//    Utilites.PrintEmployeeInfo(employee);

   // foreach (var e in employees)
   // {
   //     decimal bonus = e.CalculateBonus();
   //     string BonusLevel = bonus > 2300m ? "High" : "Low";
   //     Console.WriteLine(BonusLevel);
   // }


Project project = new Project();
project.StartDate = new DateTime(2026, 1, 1);
project.EndDate = DateTime.Now;

Utilites.CalculateDuration(project);
Console.WriteLine(Utilites.CalculateDuration(project));