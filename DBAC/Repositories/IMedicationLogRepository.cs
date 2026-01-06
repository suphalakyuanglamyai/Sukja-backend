using API.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBAC.Repositories
{
    public interface IMedicationLogRepository
    {
        Task<IEnumerable<MedicationLog>> GetAllAsync();
        Task<MedicationLog?> GetByIdAsync(int id);
        Task<IEnumerable<MedicationLog>> GetByUserIdAsync(int userId);
        Task<int> AddAsync(MedicationLog log);
        Task UpdateAsync(MedicationLog log);
        Task DeleteAsync(int id);
    }
}
