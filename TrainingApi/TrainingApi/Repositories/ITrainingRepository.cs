using TrainingApi.Models;

namespace TrainingApi.Repositories;

public interface ITrainingRepository
{
    Task<List<Training>> GetAllAsync();
    Task<Training?> GetByIdAsync(Guid id);
    Task AddAsync(Training training);
    Task UpdateAsync(Training training);
    Task DeleteAsync(Guid id);
}