using System.Text.Json;
using System.Text.Json.Serialization;
using TrainingApi.Models;

namespace TrainingApi.Repositories;

public class JsonTrainingRepository : ITrainingRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonTrainingRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<Training>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Training>();

        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Training>();

        return JsonSerializer.Deserialize<List<Training>>(json, _options)
               ?? new List<Training>();
    }

    public async Task<Training?> GetByIdAsync(Guid id)
    {
        var trainings = await GetAllAsync();
        return trainings.FirstOrDefault(t => t.Id == id);
    }

    public async Task AddAsync(Training training)
    {
        var trainings = await GetAllAsync();
        trainings.Add(training);
        await SaveAllAsync(trainings);
    }

    public async Task UpdateAsync(Training training)
    {
        var trainings = await GetAllAsync();
        var index = trainings.FindIndex(t => t.Id == training.Id);
        if (index >= 0)
        {
            trainings[index] = training;
            await SaveAllAsync(trainings);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var trainings = await GetAllAsync();
        trainings.RemoveAll(t => t.Id == id);
        await SaveAllAsync(trainings);
    }

    private async Task SaveAllAsync(List<Training> trainings)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(trainings, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}