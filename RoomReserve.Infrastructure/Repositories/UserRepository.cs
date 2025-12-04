using Microsoft.EntityFrameworkCore;
using RoomReserve.Core.Entities;
using RoomReserve.Core.Interfaces.Repositories;
using RoomReserve.Infrastructure.DBContexts;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace RoomReserve.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly RoomReserveDbContext _context;

        public UserRepository(RoomReserveDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserByResetTokenAsync(string token)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.PasswordResetToken == token);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync(Expression<Func<User, bool>> predicate)
        {
            return await _context.Users.CountAsync(predicate);
        }
    }
}
