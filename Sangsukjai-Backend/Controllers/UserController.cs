using API.DTOs;
using AutoMapper;
using DBAC.Models;
using DBAC.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sangsukjai_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();

            // ตรวจสอบว่า users ไม่เป็น null
            if (users == null)
            {
                return Ok(Enumerable.Empty<UserDto>());
            }

            // ตรวจสอบแต่ละ property ที่อาจเป็น null
            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FullName ?? string.Empty, // ป้องกัน null
                Email = u.Email ?? string.Empty,       // ป้องกัน null
                PhoneNumber = u.PhoneNumber ?? string.Empty, // ป้องกัน null
                FirstName = u.FirstName ?? string.Empty,     // ป้องกัน null
                LastName = u.LastName ?? string.Empty,       // ป้องกัน null
                CreatedAt = u.CreatedAt,
                LevelCode = u.LevelCode
            });

            return Ok(userDtos);
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // POST: api/User
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = await _userRepository.AddAsync(user);
            return CreatedAtAction(nameof(GetUser), new { id = userId }, user);
        }

        // PUT: api/User/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            await _userRepository.UpdateAsync(user);

            return NoContent();
        }

        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            await _userRepository.DeleteAsync(id);

            return NoContent();
        }



            [HttpPost("login")]
            public async Task<ActionResult<UserDto>> Login([FromBody] LoginRequest request)
            {
                // TODO: ถ้าใช้ hash รหัสผ่าน ให้ hash ก่อน
                var user = await _userRepository.GetByEmailAndPasswordAsync(request.Email, request.Password);

                if (user == null)
                    return Unauthorized("อีเมลหรือรหัสผ่านไม่ถูกต้อง");

                var userDto = new UserDto
                {
                    Id = user.Id,
                    FullName = user.FullName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.PhoneNumber ?? string.Empty,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    CreatedAt = user.CreatedAt,
                    LevelCode = user.LevelCode
                };

                return Ok(userDto);
            }
        

        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }


    }
}