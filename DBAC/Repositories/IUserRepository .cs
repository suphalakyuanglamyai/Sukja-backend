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
        Task<User?> GetByPhoneNumberAndPasswordAsync(string phoneNumber, string password);
        Task<int> AddWithReturnIdAsync(User user);
        Task<int> AddUserWithDataAsync(User user); // สำหรับเรียก stored procedure add_user(@p_user_data)
        Task<User?> GetByEmailAsync(string email); // สำหรับ Firebase login
    }
}
