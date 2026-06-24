using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace C42.Options;

public interface IWritableOptions<out T> : IOptions<T> where T : class, new()
{
    T Get(string name);
    void Update(Action<T> applyChanges);
    Task UpdateAsync(Action<T> applyChanges);
}
