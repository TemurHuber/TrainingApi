using TrainingApi.Models;
using TrainingApi.Repositories;

namespace TrainingApi.Services;

public class TrainingService : ITrainingService
{
    private readonly ITrainingRepository _repository;

    public TrainingService(ITrainingRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Training>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Training?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);

    public async Task<Training> CreateAsync(Training training)
    {
        if (string.IsNullOrWhiteSpace(training.Title))
            throw new ArgumentException("Название тренировки обязательно.");
        await _repository.AddAsync(training);
        return training;
    }

    public async Task<bool> UpdateAsync(Guid id, Training training)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;
        training.Id = id;
        await _repository.UpdateAsync(training);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, TrainingStatus status)
    {
        var training = await _repository.GetByIdAsync(id);
        if (training is null) return false;
        training.ChangeStatus(status);
        await _repository.UpdateAsync(training);
        return true;
    }
}