namespace vet.Models;

public class Pet : Animal
{
    public int Id { get; set; }
    public string? Breed { get; set; }
    public string? Sound { get; set; }
    public Patient Owner { get; set; }
    public List<Vet> Procedures { get; set; }

    public Pet(string name, string breed, int age, Patient owner, string species, List<Pet> pets)
    {
        Id = pets.Count == 0 ? 1 : pets.Max(p => p.Id) + 1;
        Name = name;
        Breed = breed;
        Sound = DoSound(species);
        Age = age;
        Owner = owner;
        Species = species;
        Procedures = new List<Vet>();
    }

    public override string DoSound(string species)
    {
        if (species.ToLower() == "dog")
            return "Woof!";
        
        if (species.ToLower() == "cat")
            return "Meow!";
        
        return "Unknown";
    }
}