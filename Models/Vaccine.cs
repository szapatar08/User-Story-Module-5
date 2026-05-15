namespace vet.Models;

public class Vaccine : Vet
{
    public override string Attend(string type, string description, List<Vet> procedures)
    {
        procedures.Add(new Vaccine()
        {
            Id = procedures.Count == 0 ? 1 : procedures.Max(p => p.Id) + 1,
            Procedure = "Vaccine",
            Type = type,
            Description = description
        });

        return "Vaccine successfully registered";
    }
}