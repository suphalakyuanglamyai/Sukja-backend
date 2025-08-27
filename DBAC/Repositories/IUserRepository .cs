using API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBAC.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<int> AddAsync(User user);
        Task DeleteAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task UpdateAsync(User user);
        Task<User?> GetByEmailAndPasswordAsync(string email, string password);
        Task<int> AddWithReturnIdAsync(User user); // เมธอดสำหรับคืนค่า ID
        Task<int> AddUserWithDataAsync(User user); // เมธอดสำหรับเรียก stored procedure

    }
}