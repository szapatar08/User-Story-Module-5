namespace vet.Interfaces;

public interface IVet<T>
{
    public string RegisterVaccine(List<T> pets);
    public string RegisterAppointment(List<T> pets);
}