namespace AbstractInterfaceTask.Models;

public abstract class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public virtual string GetFullName()
        {
        return $"{FirstName} {LastName}";
        }
}