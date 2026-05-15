namespace vet.Models;

public class Appointment : Vet
{
    public override string Attend(string type, string description, List<Vet> procedures)
    {
        procedures.Add(new Appointment()
        {
            Id = procedures.Count == 0 ? 1 : procedures.Max(p => p.Id) + 1,
            Procedure = "Appointment",
            Type = type,
            Description = description
        });

        return "Appointment successfully registered";
    }
}