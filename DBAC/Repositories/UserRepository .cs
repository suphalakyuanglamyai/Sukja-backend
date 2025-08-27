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
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(User user)
        {
            // ใช้ฟังก์ชัน add_user(@p_user_data) ตามที่ต้องการ
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "SELECT * FROM add_user(@p_user_data)",
                new
                {
                    p_user_data = new
                    {
                        full_name = user.FullName,
                        email = user.Email,
                        // เพิ่ม properties อื่นๆ ตามต้องการ
                    }
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync(
                "DELETE FROM users WHERE user_id = @Id",
                new { Id = id });
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);

            return await conn.QueryAsync<User>(@"
        SELECT 
            id AS Id,
            full_name AS FullName,
            email AS Email,
            phone_number AS PhoneNumber,
            first_name AS FirstName,
            last_name AS LastName,
            created_at AS CreatedAt,
            level_code AS LevelCode,
            password_hash AS PasswordHash
        FROM users");
        }

        public async Task<User> GetByIdAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM users WHERE user_id = @Id",
                new { Id = id });
        }

        public async Task UpdateAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync(
                "UPDATE users SET full_name = @FullName, email = @Email WHERE user_id = @UserId",
                user);
        }

        public async Task<int> AddUserWithDataAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "SELECT * FROM add_user(@p_user_data)",
                new
                {
                    p_user_data = new
                    {
                        full_name = user.FullName,
                        email = user.Email,
                        // เพิ่ม properties อื่นๆ ตามต้องการ
                    }
                },
                commandType: CommandType.StoredProcedure);
        }

        // Implement IUserRepository.AddWithReturnIdAsync (คืนค่า ID)
        public async Task<int> AddWithReturnIdAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO users (full_name, email) VALUES (@FullName, @Email) RETURNING user_id",
                user);
        }

        Task IRepository<User>.AddAsync(User entity)
        {
            return AddAsync(entity);
        }

        public Task<int> SaveChangesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetByEmailAndPasswordAsync(string email, string password)
        {
            using var conn = new NpgsqlConnection(_connectionString);

            // สำหรับทดสอบก่อน ไม่ hash password
            var sql = @"
        SELECT 
            id AS Id,
            full_name AS FullName,
            email AS Email,
            phone_number AS PhoneNumber,
            first_name AS FirstName,
            last_name AS LastName,
            created_at AS CreatedAt,
            level_code AS LevelCode,
            password_hash AS PasswordHash
        FROM users
        WHERE email = @Email AND password_hash = @Password
        LIMIT 1";

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email, Password = password });
        }


    }
}