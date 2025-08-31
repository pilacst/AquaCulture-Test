using AquaCulture.CreativeSoftware.Domain.Entities;

namespace AquaCulture.CreativeSoftware.App.Interfaces
{
    public interface IFishFarmRepository
    {
        Task<int> AddAsync(FishFarm fishFarm);
        Task<FishFarm> GetByIdAsync(int id);
        Task<IEnumerable<FishFarm>> GetListAsync(); // or GetAllAsync()
        Task<int> UpdateAsync(FishFarm fishFarm);
        Task<int> DeleteAsync(int id);
    }
}
