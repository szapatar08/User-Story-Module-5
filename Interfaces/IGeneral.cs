using vet.Models;

namespace vet.Interfaces;

public interface IGeneral<T>
{
    public string List(List<T> objects);
    public string Search(List<T> objects);
    public string Filter(List<T> objects);
    public string YoungerOlder(List<T> objects);
}