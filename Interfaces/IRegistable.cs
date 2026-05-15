using vet.Models;

namespace vet.Interfaces;

public interface IRegistable<T>
{
    public string Register(List<T> patients);
}