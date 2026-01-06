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
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "SELECT * FROM add_user(@p_user_data)",
                new
                {
                    p_user_data = new
                    {
                        full_name = user.FullName,
                        email = user.Email,
                        phone_number = user.PhoneNumber,
                        first_name = user.FirstName,
                        last_name = user.LastName,
                        level_code = user.LevelCode
                    }
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> AddWithReturnIdAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO users (full_name, email, phone_number, first_name, last_name, level_code) VALUES (@FullName, @Email, @PhoneNumber, @FirstName, @LastName, @LevelCode) RETURNING user_id",
                user);
        }

        public async Task<int> AddUserWithDataAsync(User user)
        {
            return await AddAsync(user); // same as AddAsync using stored procedure
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync(
                "DELETE FROM users WHERE id = @Id",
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
                "SELECT * FROM users WHERE id = @Id",
                new { Id = id });
        }

        public async Task UpdateAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync(
                @"UPDATE users 
                  SET full_name = @FullName, 
                      email = @Email,
                      phone_number = @PhoneNumber,
                      first_name = @FirstName,
                      last_name = @LastName,
                      level_code = @LevelCode
                  WHERE id = @Id",
                user);
        }

        public async Task<User?> GetByEmailAndPasswordAsync(string email, string password)
        {
            using var conn = new NpgsqlConnection(_connectionString);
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

        public async Task<User?> GetByEmailAsync(string email)
        {
            using var conn = new NpgsqlConnection(_connectionString);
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
                WHERE email = @Email
                LIMIT 1";

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<User?> GetByPhoneNumberAndPasswordAsync(string phoneNumber, string password)
        {
            using var conn = new NpgsqlConnection(_connectionString);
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
                WHERE phone_number = @PhoneNumber AND password_hash = @Password
                LIMIT 1";

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { PhoneNumber = phoneNumber, Password = password });
        }

        // Interface implementations
        Task IRepository<User>.AddAsync(User entity) => AddAsync(entity);

        public Task<int> SaveChangesAsync() => throw new NotImplementedException();
    }
}
