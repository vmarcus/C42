using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace C42.Options;

public class WritableOptions<T>(
    IOptionsMonitor<T> options,
    IConfigurationRoot configuration,
    string section, string file)
    : IWritableOptions<T> where T : class, new()
{
    private readonly SemaphoreSlim _loadLock = new(1, 1);

    public T Value => options.CurrentValue;
    public T Get(string name) => options.Get(name);

    public void Update(Action<T> applyChanges)
    {
        if (!_loadLock.Wait(0)) return;

        try
        {
            if (!File.Exists(file))
            {
                throw new FileNotFoundException($"Settings file {file} not found");
            }
            var textIn = File.ReadAllText(file);

            var textOut = UpdateObject(applyChanges, textIn);
            if (!string.IsNullOrEmpty(textOut))
                File.WriteAllText(file, textOut);

            configuration.Reload();
        }
        finally
        {
            _loadLock.Release();
        }
    }

    public async Task UpdateAsync(Action<T> applyChanges)
    {
        if (!await _loadLock.WaitAsync(0)) return;

        try
        {
            if (!File.Exists(file))
            {
                throw new FileNotFoundException($"Settings file {file} not found");
            }
            var textIn = await File.ReadAllTextAsync(file);

            var textOut = UpdateObject(applyChanges, textIn);
            if (!string.IsNullOrEmpty(textOut))
                await File.WriteAllTextAsync(file, textOut);

            configuration.Reload();
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private string UpdateObject(Action<T> applyChanges, string textIn)
    {
        if (App.IsFork) return string.Empty;

        var jObject = JsonConvert.DeserializeObject<JObject>(textIn);
        var sectionObject = jObject != null && jObject.TryGetValue(section, out var value)
            ? JsonConvert.DeserializeObject<T>(value.ToString())
            : (Value ?? new T());

        applyChanges(sectionObject!);

        if (jObject == null) return string.Empty;

        jObject[section] = JObject.Parse(JsonConvert.SerializeObject(sectionObject));
        var textOut = JsonConvert.SerializeObject(jObject, Formatting.Indented);

        return textOut;
    }
}
