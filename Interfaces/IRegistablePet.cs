namespace vet.Interfaces;

public interface IRegistablePet<T, TP>
{
    public string Register(List<T> pets, List<TP> patients);
}