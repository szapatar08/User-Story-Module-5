using vet.Models;

namespace vet.Services;

public class PetService
{
    public string RegisterPet(List<Pet> pets, List<Patient> patients)
    {
        Console.Write("Please enter the name of the pet: ");
        string name = Console.ReadLine()!;
        Console.Write("Please enter the breed of the pet: ");
        string breed = Console.ReadLine()!;
        Console.Write("Please enter the age of the pet: ");
        int age = int.Parse(Console.ReadLine()!);
        Console.Write("Please enter the id of the pet's owner: ");
        int id = int.Parse(Console.ReadLine()!);

        if (id < 0 || age < 0)
            return "The owner's id and the age must be bigger than 0";

        if (id.ToString().Length < 8 || id.ToString().Length > 10 || id.ToString().Length == 9)
            return "The owner's id must be 8 or 10 characters";
        
        Patient? owner = patients.FirstOrDefault(p => p.Id == id);
        
        if(owner == null)
            return "The owner's patient does not exist";
        
        pets.Add(new Pet(name, breed, age, owner, pets));
        return "Pet Successfully Registered";
    }

    public string ListPets(List<Pet> pets)
    {
        if (pets.Count == 0)
            return "There are not patients registered";

        string r = "******Pets*******\n";

        foreach (var pet in pets)
        {
            r += $"Id: {pet.Id}" +
                 $"Name: {pet.Name}\n" +
                 $"Breed: {pet.Breed}\n" +
                 $"Age: {pet.Age}\n" +
                 $"Owner's Name: {pet.Owner.Name}\n\n";
        }
        
        return r;
    }
    
    public string SearchPets(List<Pet> pets)
    {
        if (pets.Count == 0)
            return "There are not patients registered";

        Console.Write("Please enter the name of the pet: ");
        string name = Console.ReadLine()!.ToLower();
        
        string r = "******Pets*******\n";
        
        if(!pets.Exists(p => p.Name.ToLower() == name))
            return "There are not pets registered with that name";

        foreach (var pet in pets)
        {
            if(pet.Name.ToLower() == name)
            {
                r += $"Id: {pet.Id}" +
                  $"Name: {pet.Name}\n" +
                  $"Breed: {pet.Breed}\n" +
                  $"Age: {pet.Age}\n" +
                  $"Owner's Name: {pet.Owner.Name}\n\n";
            }
        }
        
        return r;
    }
}