using AquaCulture.CreativeSoftware.App.Interfaces;
using AquaCulture.CreativeSoftware.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AquaCulture.CreativeSoftware.Infra.Repositories
{
    public class FishFarmRepository(ApplicationDbContext _context, IUnitOfWork _unitOfWork) : IFishFarmRepository
    {
        // Add
        public async Task<int> AddAsync(FishFarm fishFarm)
        {
            await _context.FishFarm.AddAsync(fishFarm);
            return await _unitOfWork.SaveChangesAsync();
        }

        // Get by ID
        public async Task<FishFarm> GetByIdAsync(int id)
        {
            return await _context
                .FishFarm
                .Include(f => f.Workers)
                .Where(f => f.Id == id)
                ?.FirstOrDefaultAsync();
        }

        // Get List
        public async Task<IEnumerable<FishFarm>> GetListAsync()
        {
            return await _context.FishFarm.Include(x => x.Workers).ToListAsync();
        }

        // Update
        public async Task<int> UpdateAsync(FishFarm fishFarm)
        {
            _context.FishFarm.Update(fishFarm);
            return await _unitOfWork.SaveChangesAsync();
        }

        // Delete
        public async Task<int> DeleteAsync(int id)
        {
            var fishFarm = await _context.FishFarm.FindAsync(id);
            if (fishFarm != null)
            {
                _context.FishFarm.Remove(fishFarm);
            }
            return 0;
        }
    }
}