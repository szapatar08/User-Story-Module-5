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
                    Console.WriteLine(new PatientService().Register(patients));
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
                      "1 - Patients\n" +
                      "2 - Register a pet\n" +
                      "3 - Quit\n" +
                      "Please enter a valid option: ");
        try
        {
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.Write("*****Patients******\n" +
                                  "1 - Register a patient\n" +
                                  "2 - List all patients\n" +
                                  "3 - Search a patient\n" +
                                  "4 - Filter patient by age\n" +
                                  "5 - Order patient by age\n" +
                                  "6 - Older and younger patient\n" +
                                  "7 - Quit\n" +
                                  "Please enter a valid option: ");
                    int op1 = int.Parse(Console.ReadLine()!);
                    switch (op1)
                    {
                        case 1:
                            Console.WriteLine(new PatientService().Register(patients));
                            Console.ReadLine();
                            break;
                
                        case 2:
                            Console.WriteLine(new PatientService().List(patients));
                            Console.ReadLine();
                            break;
                
                        case 3:
                            Console.WriteLine(new PatientService().Search(patients));
                            Console.ReadLine();
                            break;
                        
                        case 4:
                            Console.WriteLine(new PatientService().Filter(patients));
                            Console.ReadLine();
                            break;
                        
                        case 5:
                            Console.WriteLine(new PatientService().OrderByAge(patients));
                            Console.ReadLine();
                            break;
                        
                        case 6:
                            Console.WriteLine(new PatientService().YoungerOlder(patients));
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
                    break;
                
                case 2:
                    Console.WriteLine(new PetService().Register(pets, patients));
                    Console.ReadLine();
                    break;
                
                case 3:
                    t = false;
                    break;
                
                case >3:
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
                      "1 - Patients\n" +
                      "2 - Pets\n" +
                      "3 - Appointment" +
                      "4 - Quit\n" +
                      "Please enter a valid option: ");
        try
        {
            int op = int.Parse(Console.ReadLine()!);

            switch (op)
            {
                case 1:
                    Console.Write("*****Patients******\n" +
                                  "1 - Register a patient\n" +
                                  "2 - List all patients\n" +
                                  "3 - Search a patient\n" +
                                  "4 - Filter patient by age\n" +
                                  "5 - Order patient by age\n" +
                                  "6 - Older and younger patient\n" +
                                  "7 - Quit\n" +
                                  "Please enter a valid option: ");
                    int op1 = int.Parse(Console.ReadLine()!);
                    switch (op1)
                    {
                        case 1:
                            Console.WriteLine(new PatientService().Register(patients));
                            Console.ReadLine();
                            break;
                
                        case 2:
                            Console.WriteLine(new PatientService().List(patients));
                            Console.ReadLine();
                            break;
                
                        case 3:
                            Console.WriteLine(new PatientService().Search(patients));
                            Console.ReadLine();
                            break;
                        
                        case 4:
                            Console.WriteLine(new PatientService().Filter(patients));
                            Console.ReadLine();
                            break;
                        
                        case 5:
                            Console.WriteLine(new PatientService().OrderByAge(patients));
                            Console.ReadLine();
                            break;
                        
                        case 6:
                            Console.WriteLine(new PatientService().YoungerOlder(patients));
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
                    break;
                
                case 2:
                    Console.Write("*****Pets******\n" +
                                  "1 - Register a pet\n" +
                                  "2 - List all pets\n" +
                                  "3 - Search pets\n" +
                                  "4 - Filter the pets by breed\n" +
                                  "5 - How many pets has each breed\n" +
                                  "6 - The older and the younger pet\n" +
                                  "7 - Quit\n" +
                                  "Please enter a valid option: ");
                    int op2 = int.Parse(Console.ReadLine()!);
                    switch (op2)
                    {
                        case 1:
                            Console.WriteLine(new PetService().Register(pets, patients));
                            Console.ReadLine();
                            break;
                
                        case 2:
                            Console.WriteLine(new PetService().List(pets));
                            Console.ReadLine();
                            break;
                
                        case 3:
                            Console.WriteLine(new PetService().Search(pets));
                            Console.ReadLine();
                            break;
                        
                        case 4:
                            Console.WriteLine(new PetService().Filter(pets));
                            Console.ReadLine();
                            break;
                        
                        case 5:
                            Console.WriteLine(new PetService().PetPerBreed(pets));
                            Console.ReadLine();
                            break;
                        
                        case 6:
                            Console.WriteLine(new PetService().YoungerOlder(pets));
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
                    break;
                
                case 3:
                    Console.Write("*****Patients******\n" +
                                  "1 - Register an appointment\n" +
                                  "2 - Register a vaccine\n" +
                                  "3 - Quit\n" +
                                  "Please enter a valid option: ");
                    int op3 = int.Parse(Console.ReadLine()!);
                    switch (op3)
                    {
                        case 1:
                            Console.WriteLine(new VetService().RegisterAppointment(pets));
                            Console.ReadLine();
                            break;
                
                        case 2:
                            Console.WriteLine(new VetService().RegisterVaccine(pets));
                            Console.ReadLine();
                            break;
                        
                        case 3:
                            t = false;
                            break;
                
                        case >3:
                            Console.WriteLine("Please enter a valid option");
                            Console.ReadLine();
                            break;
                    }
                    break;
                
                case 4:
                    t = false;
                    break;
                
                case >4:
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
