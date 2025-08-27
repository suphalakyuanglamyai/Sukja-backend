using API.DTOs;
using Dapper;
using DBAC.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DBAC.Repositories
{
    public  class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ==================== CRUD Operations ====================

        public async Task<int> AddAsync(Patient patient)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(
                    "SELECT * FROM add_patient(@p_patient_data)",
                    new
                    {
                        p_patient_data = new
                        {
                            first_name = patient.FirstName,
                            last_name = patient.LastName,
                            gender = patient.Gender,
                            birth_date = patient.BirthDate,
                            id_card = patient.IdCard,
                            address = patient.Address,
                            phone = patient.Phone,
                            email = patient.Email
                        }
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(
                    "SELECT * FROM delete_patient(@p_patient_id)",
                    new { p_patient_id = id },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            return await conn.QueryAsync<Patient>(
                "SELECT * FROM get_patients()", // ยังใช้ SELECT อยู่
                commandType: CommandType.Text); // เปลี่ยนเป็น Text
        }

        public async Task UpdateAsync(Patient patient)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(
                    "SELECT * FROM update_patient(@p_patient_id, @p_patient_data)",
                    new
                    {
                        p_patient_id = patient.PatientId,
                        p_patient_data = new
                        {
                            first_name = patient.FirstName,
                            last_name = patient.LastName,
                            gender = patient.Gender,
                            birth_date = patient.BirthDate,
                            id_card = patient.IdCard,
                            address = patient.Address,
                            phone = patient.Phone,
                            email = patient.Email
                        }
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }

        // ==================== Special Queries ====================

        public async Task<Patient> GetByIdAsync(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Patient>(
                    "SELECT * FROM get_patient_by_id(@p_id)",
                    new { p_id = id },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<Patient>> GetPaginatedAsync(int skip, int take)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.QueryAsync<Patient>(
                    "SELECT * FROM get_patients_paginated(@p_skip, @p_take)",
                    new { p_skip = skip, p_take = take },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetTotalCountAsync()
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(
                    "SELECT * FROM get_patients_count()",
                    commandType: CommandType.StoredProcedure);
            }
        }

        // ==================== Kin Contact Operations ====================

        public async Task<IEnumerable<Patient>> GetPatientsWithKinContactAsync(int offset, int limit)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.QueryAsync<Patient, KinContact, Patient>(
                    "SELECT * FROM get_patients_with_kin(@p_offset, @p_limit)",
                    (patient, kinContact) => {
                        patient.KinContacts ??= new List<KinContact>();
                        if (kinContact != null)
                            patient.KinContacts.Add(kinContact);
                        return patient;
                    },
                    new { p_offset = offset, p_limit = limit },
                    splitOn: "kin_contact_id",
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<Patient> GetByIdWithKinContactAsync(decimal id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var result = await conn.QueryAsync<Patient, KinContact, Patient>(
                    "SELECT * FROM get_patient_with_kin_by_id(@p_id)",
                    (patient, kinContact) => {
                        patient.KinContacts ??= new List<KinContact>();
                        if (kinContact != null)
                            patient.KinContacts.Add(kinContact);
                        return patient;
                    },
                    new { p_id = id },
                    splitOn: "kin_contact_id",
                    commandType: CommandType.StoredProcedure);

                return result.FirstOrDefault();
            }
        }

        // ==================== Transaction Support ====================

        public async Task<int> AddAsync(Patient patient, NpgsqlConnection conn, NpgsqlTransaction tran)
        {
            return await conn.ExecuteScalarAsync<int>(
                "SELECT * FROM add_patient(@p_patient_data)",
                new
                {
                    p_patient_data = new
                    {
                        first_name = patient.FirstName,
                        last_name = patient.LastName,
                        // ... properties อื่นๆ
                    }
                },
                transaction: tran,
                commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Patient patient, NpgsqlConnection conn, NpgsqlTransaction tran)
        {
            await conn.ExecuteAsync(
                "SELECT * FROM update_patient(@p_patient_id, @p_patient_data)",
                new
                {
                    p_patient_id = patient.PatientId,
                    p_patient_data = new
                    {
                        // ... properties ที่ต้องการอัปเดต
                    }
                },
                transaction: tran,
                commandType: CommandType.StoredProcedure);
        }

        // ==================== Other Implementations ====================

        public async Task<bool> ExistsAsync(decimal id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<bool>(
                    "SELECT * FROM patient_exists(@p_id)",
                    new { p_id = id },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> AddPatient(Patient patient)
        {
            return await AddAsync(patient);
        }

        public async Task SaveChangesAsync()
        {
            // ไม่จำเป็นเมื่อใช้ stored procedures
            await Task.CompletedTask;
        }

        // เมธอดที่ยังไม่ได้ implement
        public async Task<IEnumerable<Patient>> GetPatientWithKinContactPaginatedAsync(int skip, int take)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Patient>> GetPatientWithKinContactFilterPaginatedAsync(int skip, int pageSize, string filterJson)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetFilteredTotalCountAsync(string filterJson)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(decimal id)
        {
            throw new NotImplementedException();
        }

        public Task<Patient> GetByIdAsync(decimal id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Patient>> SearchPatientsAsync(string keyword = null, DateTime? fromDate = null, DateTime? toDate = null, string gender = null, int skip = 0, int take = 10)
        {
            throw new NotImplementedException();
        }

        public Task<object> GetPatientStatisticsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<int> BulkInsertPatientsAsync(IEnumerable<Patient> patients)
        {
            throw new NotImplementedException();
        }

        Task IRepository<Patient>.AddAsync(Patient entity)
        {
            return AddAsync(entity);
        }

        Task<int> IRepository<Patient>.SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}