namespace vet.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    
    public List<Pet> Pets { get; set; }

    public Patient(int id, string name, int age, string email)
    {
        Id = id;
        Name = name;
        Age = age;
        Email = email;
        Pets = new List<Pet>();
    }
}