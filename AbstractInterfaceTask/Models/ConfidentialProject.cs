namespace AbstractInterfaceTask.Models;

public sealed record class ConfidentialProject:Project
{
    public string SecurityLevel { get; init; }
    
}