using AquaCulture.CreativeSoftware.App.Interfaces;

namespace AquaCulture.CreativeSoftware.Infra
{
    public class UnitOfWork(ApplicationDbContext _context) : IUnitOfWork
    {

        //public IFishFarmRepository FishFarms { get; }
        //public IWorkerRepository Workers { get; }

        //public UnitOfWork(FishFarmDbContext context)
        //{
        //    _context = context;
        //    FishFarms = new FishFarmRepository(_context);
        //    Workers = new WorkerRepository(_context);
        //}

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
