using vet.Models;
using vet.Services;

bool t = true;
List<Patient> patients = new List<Patient>();
List<Pet> pets = new List<Pet>();

while (t)
{
    Console.Clear();
    
    if (patients.Count == 0 && pets.Count == 0)
    {
        Console.Write("*****VET******\n" +
                      "1 - Register a patient\n" +
                      "2 - Quit\n" +
                      "Please enter a valid option: ");
        try
        {
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.WriteLine(new PatientService().RegisterPatient(patients));
                    Console.ReadLine();
                    break;
                
                case 2:
                    t = false;
                    break;
                
                case >2:
                    Console.WriteLine("Please enter a valid option");
                    Console.ReadLine();
                    break;
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Please enter a valid option");
            Console.ReadLine();
        }
    }
    else if (pets.Count == 0)
    {
        Console.Write("*****VET******\n" +
                      "1 - Register a patient\n" +
                      "2 - List all patients\n" +
                      "3 - Search a patient\n" +
                      "4 - Register a pet\n" +
                      "5 - Quit\n" +
                      "Please enter a valid option: ");
        try
        {
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.WriteLine(new PatientService().RegisterPatient(patients));
                    Console.ReadLine();
                    break;
                
                case 2:
                    Console.WriteLine(new PatientService().ListPatients(patients));
                    Console.ReadLine();
                    break;
                
                case 3:
                    Console.WriteLine(new PatientService().SearchPatient(patients));
                    Console.ReadLine();
                    break;
                
                case 4:
                    Console.WriteLine(new PetService().RegisterPet(pets, patients));
                    Console.ReadLine();
                    break;
                
                case 5:
                    t = false;
                    break;
                
                case >5:
                    Console.WriteLine("Please enter a valid option");
                    Console.ReadLine();
                    break;
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Please enter a valid option");
            Console.ReadLine();
        }
    }
    else
    {
        Console.Write("*****VET******\n" +
                      "1 - Register a patient\n" +
                      "2 - List all patients\n" +
                      "3 - Search a patient\n" +
                      "4 - Register a pet\n" +
                      "5 - List all pets\n" +
                      "6 - Search pets" +
                      "7 - Quit\n" +
                      "Please enter a valid option: ");
        try
        {
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.WriteLine(new PatientService().RegisterPatient(patients));
                    Console.ReadLine();
                    break;
                
                case 2:
                    Console.WriteLine(new PatientService().ListPatients(patients));
                    Console.ReadLine();
                    break;
                
                case 3:
                    Console.WriteLine(new PatientService().SearchPatient(patients));
                    Console.ReadLine();
                    break;
                
                case 4:
                    Console.WriteLine(new PetService().RegisterPet(pets, patients));
                    Console.ReadLine();
                    break;
                
                case 5:
                    Console.WriteLine(new PetService().ListPets(pets));
                    Console.ReadLine();
                    break;
                
                case 6:
                    Console.WriteLine(new PetService().ListPets(pets));
                    Console.ReadLine();
                    break;
                
                case 7:
                    t = false;
                    break;
                
                case >7:
                    Console.WriteLine("Please enter a valid option");
                    Console.ReadLine();
                    break;
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Please enter a valid option");
            Console.ReadLine();
        }
    }
}
