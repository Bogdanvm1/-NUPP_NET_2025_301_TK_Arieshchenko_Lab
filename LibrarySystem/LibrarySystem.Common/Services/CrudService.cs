namespace LibrarySystem.Common.Services;

public class CrudService<T> : ICrudService<T>
{
    private readonly List<T> _items = new();

    // делегат
    public delegate void CrudOperation(string message);

    // событие
    public event CrudOperation OnOperation;

    public void Create(T element)
    {
        _items.Add(element);

        OnOperation?.Invoke("Element created");
    }

    public T Read(Guid id)
    {
        return _items.FirstOrDefault();
    }

    public IEnumerable<T> ReadAll()
    {
        return _items;
    }

    public void Update(T element)
    {
        OnOperation?.Invoke("Element updated");
    }

    public void Remove(T element)
    {
        _items.Remove(element);

        OnOperation?.Invoke("Element removed");
    }

    // статический метод
    public static void PrintServiceInfo()
    {
        Console.WriteLine("CRUD Service is working");
    }
}