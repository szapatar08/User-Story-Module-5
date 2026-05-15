using vet.Interfaces;
using vet.Models;

namespace vet.Services;

public class PetService : IRegistablePet<Pet, Patient>, IGeneral<Pet>
{
    public string Register(List<Pet> pets, List<Patient> patients)
    {
        Console.Write("Please enter the name of the pet: ");
        string name = Console.ReadLine()!;
        Console.Write("Please enter the species of the pet: ");
        string species = Console.ReadLine()!;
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

        Pet pet = new Pet(name, breed, age, owner, species, pets);
        
        patients.First(p => p.Id == id).Pets.Add(pet);
        pets.Add(pet);
        return "Pet Successfully Registered";
    }

    public string List(List<Pet> pets)
    {
        if (pets.Count == 0)
            return "There are not patients registered";

        string r = "******Pets*******\n";

        foreach (var pet in pets)
        {
            r += $"Id: {pet.Id}" +
                 $"Name: {pet.Name}\n" +
                 $"Species: {pet.Species}\n" +
                 $"Breed: {pet.Breed}\n" +
                 $"Age: {pet.Age}\n" +
                 $"Owner's Name: {pet.Owner.Name}\n\n";
        }
        
        return r;
    }
    
    public string Search(List<Pet> pets)
    {
        if (pets.Count == 0)
            return "There are not patients registered";

        Console.Write("Please enter the name of the pet: ");
        string name = Console.ReadLine()!.ToLower();
        
        string r = "******Pets*******\n";
        
        if(!pets.Exists(p => p.Name?.ToLower() == name))
            return "There are not pets registered with that name";

        foreach (var pet in pets)
        {
            if(pet.Name?.ToLower() == name)
            {
                r += $"Id: {pet.Id}" +
                     $"Name: {pet.Name}\n" +
                     $"Species: {pet.Species}\n" +
                     $"Breed: {pet.Breed}\n" +
                     $"Age: {pet.Age}\n" +
                     $"Owner's Name: {pet.Owner.Name}\n\n";
            }
        }
        
        return r;
    }

    public string Filter(List<Pet> pets)
    {
        Console.Write("Please enter the breed: ");
        string breed = Console.ReadLine()!.ToLower();
        
        string r = "******Pets*******\n";
        
        if(!pets.Exists(p => p.Breed?.ToLower() == breed))
            return "There are not pets registered with that name";

        foreach (var pet in pets)
        {
            if(pet.Breed?.ToLower() == breed)
            {
                r += $"Id: {pet.Id}" +
                     $"Name: {pet.Name}\n" +
                     $"Species: {pet.Species}\n" +
                     $"Breed: {pet.Breed}\n" +
                     $"Age: {pet.Age}\n" +
                     $"Owner's Name: {pet.Owner.Name}\n\n";
            }
        }
        
        return r;  
    }

    public string PetPerBreed(List<Pet> pets)
    {
        string r = "";
        
        foreach (var pet in pets)
        {
            string species = pet.Species.ToLower();
            int i = 0;
            foreach (var p in pets)
            {
                if (p.Species.ToLower() == species)
                {
                    i += 1;
                    pets.Remove(p);
                }
            }

            r += $"{species}: {i}";
        }
        
        return r;
    }

    public string YoungerOlder(List<Pet> pets)
    {
        Pet younger = pets.MaxBy(p => p.Age)!;
        Pet older = pets.MinBy(p => p.Age)!;

        string r = "*****Pets*****\n" +
                   $"Id: {younger.Id}" +
                   $"Name: {younger.Name}\n" +
                   $"Species: {younger.Species}\n" +
                   $"Breed: {younger.Breed}\n" +
                   $"Age: {younger.Age}\n" +
                   $"Owner's Name: {younger.Owner.Name}\n\n" +
                   $"Id: {older.Id}" +
                   $"Name: {older.Name}\n" +
                   $"Species: {older.Species}\n" +
                   $"Breed: {older.Breed}\n" +
                   $"Age: {older.Age}\n" +
                   $"Owner's Name: {older.Owner.Name}\n";
        
        return r;

    }
}