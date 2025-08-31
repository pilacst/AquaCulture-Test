using AquaCulture.CreativeSoftware.Domain.Entities;

namespace AquaCulture.CreativeSoftware.App.Interfaces
{
    public interface IWorkerRepository
    {
        Task<int> AddAsync(Worker worker);
        Task<Worker> GetByIdAsync(int id);
        Task<IEnumerable<Worker>> GetListAsync();
        Task<int> UpdateAsync(Worker worker);
        Task<int> DeleteAsync(int id);
    }
}
