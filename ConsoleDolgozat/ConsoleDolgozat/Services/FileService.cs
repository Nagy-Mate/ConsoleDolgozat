using ConsoleDolgozat.Models;
using System.Text.Json;

namespace ConsoleDolgozat.Services;

public class FileService
{
    private readonly string defaultFilePath = "autoparts_orders.json";
    public Data ReadFile()
    {
        var jsonData = File.ReadAllText(defaultFilePath);
        var data = JsonSerializer.Deserialize<Data>(jsonData);
        return data;
    }

}
