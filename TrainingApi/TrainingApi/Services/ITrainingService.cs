using TrainingApi.Models;

namespace TrainingApi.Services;

public interface ITrainingService
{
    Task<List<Training>> GetAllAsync();
    Task<Training?> GetByIdAsync(Guid id);
    Task<Training> CreateAsync(Training training);
    Task<bool> UpdateAsync(Guid id, Training training);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ChangeStatusAsync(Guid id, TrainingStatus status);
}