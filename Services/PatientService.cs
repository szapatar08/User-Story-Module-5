using vet.Models;

namespace vet.Services;

public class PatientService
{
    public string RegisterPatient(List<Patient> patients)
    {
        Console.Write("\nPlease enter the national id of the patient: ");
        int id = int.Parse(Console.ReadLine()!);
        Console.Write("Please enter the name of the patient: ");
        string name = Console.ReadLine()!;
        Console.Write("Please enter the age of the patient: ");
        int age = int.Parse(Console.ReadLine()!);
        Console.Write("Please enter the email of the patient: ");
        string email = Console.ReadLine()!;

        if (id < 0 || age < 0)
            return "The id and the age must be bigger than 0";

        if (id.ToString().Length < 8 || id.ToString().Length > 10 || id.ToString().Length == 9)
            return "The id must be 8 or 10 characters";
        
        patients.Add(new Patient(id, name, age, email));
        return "Patient Successfully Registered";
    }

    public string ListPatients(List<Patient> patients)
    {
        if (patients.Count == 0)
            return "There are not patients registered";

        string r = "******Patients*******\n";

        foreach (var patient in patients)
        {
            r += $"Id: {patient.Id}\n" +
                 $"Name: {patient.Name}\n" +
                 $"Age: {patient.Age}\n" +
                 $"Email: {patient.Email}\n\n";
        }
        
        return r;
    }

    public string SearchPatient(List<Patient> patients)
    {
        if (patients.Count == 0)
            return "There are not patients registered";

        Console.Write("Please enter the national id of the patient: ");
        int id = int.Parse(Console.ReadLine()!);

        if (!patients.Exists(p => p.Id == id))
            return "There are not patients registered with that id";

        string r = "******Patient*******\n";

        foreach (var patient in patients)
        {
            if (patient.Id == id)
            {
                r += $"Id: {patient.Id}\n" +
                     $"Name: {patient.Name}\n" +
                     $"Age: {patient.Age}\n" +
                     $"Email: {patient.Email}\n\n";
            }
        }
        
        return r;
    }
}