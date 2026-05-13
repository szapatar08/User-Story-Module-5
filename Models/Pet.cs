namespace vet.Models;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Breed { get; set; }
    public int Age { get; set; }
    public Patient Owner { get; set; }

    public Pet(string name, string breed, int age, Patient owner, List<Pet> pets)
    {
        Id = pets.Count == 0 ? 1 : pets.Max(p => p.Id) + 1;
        Name = name;
        Breed = breed;
        Age = age;
        Owner = owner;
    }
}