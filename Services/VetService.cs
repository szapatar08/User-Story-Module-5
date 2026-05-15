using vet.Models;

namespace vet.Services;

public class VetService
{
    public string RegisterVaccine(List<Pet> pets)
    {
        Console.Write("Please enter the id of the pet: ");
        int id = int.Parse(Console.ReadLine()!);

        if (!pets.Exists(p => p.Id == id))
        {
            return "Pet not found";
        }

        Console.Write("Please enter the vaccine's type: ");
        string type = Console.ReadLine()!;
        Console.Write("Please enter the procedure's description: ");
        string description = Console.ReadLine()!;

        return new Vaccine().Attend(type, description, pets.First(p => p.Id == id).Procedures);
    }
    
    public string RegisterAppointment(List<Pet> pets)
    {
        Console.Write("Please enter the id of the pet: ");
        int id = int.Parse(Console.ReadLine()!);

        if (!pets.Exists(p => p.Id == id))
        {
            return "Pet not found";
        }

        Console.Write("Please enter the appointment's type: ");
        string type = Console.ReadLine()!;
        Console.Write("Please enter the procedure's description: ");
        string description = Console.ReadLine()!;

        return new Appointment().Attend(type, description, pets.First(p => p.Id == id).Procedures);
    }
}