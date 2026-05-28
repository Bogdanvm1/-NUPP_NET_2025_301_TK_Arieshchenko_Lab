using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;

namespace LibrarySystem.Common.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T>
{
    private readonly ConcurrentBag<T> _items = new();

    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private readonly string _filePath = "data.json";

    public async Task<bool> CreateAsync(T element)
    {
        await Task.Run(() =>
        {
            _items.Add(element);
        });

        return true;
    }

    public async Task<T> ReadAsync(Guid id)
    {
        return await Task.Run(() =>
        {
            return _items.FirstOrDefault();
        });
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
    {
        return await Task.Run(() => _items.AsEnumerable());
    }

    // пагинация
    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        return await Task.Run(() =>
        {
            return _items
                .Skip((page - 1) * amount)
                .Take(amount);
        });
    }

    public async Task<bool> UpdateAsync(T element)
    {
        await Task.Delay(1);

        return true;
    }

    public async Task<bool> RemoveAsync(T element)
    {
        await Task.Run(() =>
        {
        });

        return true;
    }

    // async save
    public async Task<bool> SaveAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            var json = JsonSerializer.Serialize(_items);

            await File.WriteAllTextAsync(_filePath, json);

            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}