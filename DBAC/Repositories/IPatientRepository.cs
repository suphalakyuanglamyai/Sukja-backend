using API.DTOs;
using DBAC.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBAC.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        // ==================== Basic CRUD Operations ====================
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<int> AddAsync(Patient patient);
        Task UpdateAsync(Patient patient);
        Task DeleteAsync(decimal id);

        // ==================== Advanced CRUD Operations ====================
        Task<Patient> GetByIdAsync(decimal id);
        Task<bool> ExistsAsync(decimal id);
        Task<int> AddPatient(Patient patient);

        // ==================== Pagination Operations ====================
        Task<IEnumerable<Patient>> GetPaginatedAsync(int skip, int take);
        Task<int> GetTotalCountAsync();
        Task<int> GetFilteredTotalCountAsync(string filterJson);

        // ==================== Kin Contact Operations ====================
        Task<IEnumerable<Patient>> GetPatientsWithKinContactAsync(int offset, int limit);
        Task<IEnumerable<Patient>> GetPatientWithKinContactPaginatedAsync(int skip, int take);
        Task<IEnumerable<Patient>> GetPatientWithKinContactFilterPaginatedAsync(int skip, int pageSize, string filterJson);
        Task<Patient> GetByIdWithKinContactAsync(decimal id);

        // ==================== Transaction Support Operations ====================
        Task<int> AddAsync(Patient patient, NpgsqlConnection conn, NpgsqlTransaction tran);
        Task UpdateAsync(Patient patientModel, NpgsqlConnection conn, NpgsqlTransaction tran);

        // ==================== Stored Procedure Specific Operations ====================
        /// <summary>
        /// Searches patients with advanced filtering options
        /// </summary>
        Task<IEnumerable<Patient>> SearchPatientsAsync(
            string keyword = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string gender = null,
            int skip = 0,
            int take = 10);

        /// <summary>
        /// Gets patient statistics (count by gender, age group, etc.)
        /// </summary>
        Task<object> GetPatientStatisticsAsync();

        /// <summary>
        /// Bulk insert patients
        /// </summary>
        Task<int> BulkInsertPatientsAsync(IEnumerable<Patient> patients);
    }
}