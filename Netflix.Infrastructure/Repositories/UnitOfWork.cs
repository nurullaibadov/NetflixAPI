using System.Threading.Tasks;
using Netflix.Domain.Interfaces;
using Netflix.Infrastructure.Data;

namespace Netflix.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) => _context = context;
        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
    }
}
