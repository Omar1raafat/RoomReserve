using RoomReserve.Core.Entities;
using System.Threading.Tasks;

namespace RoomReserve.Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetUserByResetTokenAsync(string token);
        Task<IEnumerable<User>> GetAllAsync();
        Task<int> CountAsync(System.Linq.Expressions.Expression<System.Func<User, bool>> predicate);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
    }
}
