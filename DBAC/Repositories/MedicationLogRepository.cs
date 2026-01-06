using API.DTOs;
using Dapper;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBAC.Repositories
{
    public class MedicationLogRepository : IMedicationLogRepository
    {
        private readonly string _connectionString;

        public MedicationLogRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<MedicationLog>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    id AS Id,
                    user_id AS UserId,
                    medication_id AS MedicationId,
                    taken_at AS TakenAt,
                    note AS Note,
                    scheduled_time AS ScheduledTime,
                    status::text AS Status,
                    created_at AS CreatedAt
                FROM medication_logs
                ORDER BY taken_at DESC";
            return await conn.QueryAsync<MedicationLog>(sql);
        }

        public async Task<MedicationLog?> GetByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    id AS Id,
                    user_id AS UserId,
                    medication_id AS MedicationId,
                    taken_at AS TakenAt,
                    note AS Note,
                    scheduled_time AS ScheduledTime,
                    status::text AS Status,
                    created_at AS CreatedAt
                FROM medication_logs
                WHERE id = @Id";
            return await conn.QueryFirstOrDefaultAsync<MedicationLog>(sql, new { Id = id });
        }

        public async Task<IEnumerable<MedicationLog>> GetByUserIdAsync(int userId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    id AS Id,
                    user_id AS UserId,
                    medication_id AS MedicationId,
                    taken_at AS TakenAt,
                    note AS Note,
                    scheduled_time AS ScheduledTime,
                    status::text AS Status,
                    created_at AS CreatedAt
                FROM medication_logs
                WHERE user_id = @UserId
                ORDER BY taken_at DESC";
            return await conn.QueryAsync<MedicationLog>(sql, new { UserId = userId });
        }

        public async Task<int> AddAsync(MedicationLog log)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                INSERT INTO medication_logs (user_id, medication_id, taken_at, note, scheduled_time, status)
                VALUES (@UserId, @MedicationId, @TakenAt, @Note, @ScheduledTime, @Status::medication_status)
                RETURNING id";
            return await conn.ExecuteScalarAsync<int>(sql, log);
        }

        public async Task UpdateAsync(MedicationLog log)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                UPDATE medication_logs
                SET user_id = @UserId,
                    medication_id = @MedicationId,
                    taken_at = @TakenAt,
                    note = @Note,
                    scheduled_time = @ScheduledTime,
                    status = @Status::medication_status
                WHERE id = @Id";
            await conn.ExecuteAsync(sql, log);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM medication_logs WHERE id = @Id", new { Id = id });
        }
    }
}
