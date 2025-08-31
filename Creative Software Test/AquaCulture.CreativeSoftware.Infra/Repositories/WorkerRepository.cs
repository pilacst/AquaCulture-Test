using AquaCulture.CreativeSoftware.App.Interfaces;
using AquaCulture.CreativeSoftware.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AquaCulture.CreativeSoftware.Infra.Repositories
{
    public class WorkerRepository(ApplicationDbContext context, IUnitOfWork _unitOfWork) : IWorkerRepository
    {
        private readonly ApplicationDbContext _context = context;

        // Add
        public async Task<int> AddAsync(Worker worker)
        {
            await _context.Worker.AddAsync(worker);
            return await _unitOfWork.SaveChangesAsync();
        }

        // Get by ID
        public async Task<Worker> GetByIdAsync(int id)
        {
            return await _context.Worker.FindAsync(id);
        }

        // Get List
        public async Task<IEnumerable<Worker>> GetListAsync()
        {
            return await _context.Worker.ToListAsync();
        }

        // Update
        public async Task<int> UpdateAsync(Worker worker)
        {
            _context.Worker.Update(worker);
            return await _unitOfWork.SaveChangesAsync();
        }

        // Delete
        public async Task<int> DeleteAsync(int id)
        {
            var worker = await _context.Worker.FindAsync(id);
            if (worker != null)
            {
                _context.Worker.Remove(worker);
                return await _unitOfWork.SaveChangesAsync();
            }

            return 0;
        }
    }
}