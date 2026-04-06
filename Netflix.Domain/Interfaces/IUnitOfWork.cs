using System.Threading.Tasks;

namespace Netflix.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveAsync();
    }
}
