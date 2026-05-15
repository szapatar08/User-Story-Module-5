namespace vet.Models;

public class Vet
{
     public int Id { get; set; }
     public string? Procedure { get; set; }
     public string? Type { get; set; }
     public string? Description { get; set; }
     
     public virtual string Attend(string type, string description, List<Vet> procedures)
     {
          procedures.Add(new Vet()
          {
               Id = procedures.Count == 0 ? 1 : procedures.Max(p => p.Id) + 1,
               Procedure = "Default",
               Type = type,
               Description = description
          });

          return "Appointment successfully registered";
     }
}