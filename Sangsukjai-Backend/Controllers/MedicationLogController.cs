using API.DTOs;
using DBAC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Sangsukjai_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicationLogController : ControllerBase
    {
        private readonly IMedicationLogRepository _repository;

        public MedicationLogController(IMedicationLogRepository repository)
        {
            _repository = repository;
        }

        // GET: api/MedicationLog
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _repository.GetAllAsync();
            return Ok(new { Success = true, Data = logs });
        }

        // GET: api/MedicationLog/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _repository.GetByIdAsync(id);
            if (log == null)
                return NotFound(new { Success = false, Message = "ไม่พบข้อมูล" });

            return Ok(new { Success = true, Data = log });
        }

        // GET: api/MedicationLog/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var logs = await _repository.GetByUserIdAsync(userId);
            return Ok(new { Success = true, Data = logs });
        }

        // POST: api/MedicationLog
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicationLog log)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Success = false, Errors = ModelState });

            var id = await _repository.AddAsync(log);
            log.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, new { Success = true, Data = log });
        }

        // PUT: api/MedicationLog/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicationLog log)
        {
            if (id != log.Id)
                return BadRequest(new { Success = false, Message = "ID ไม่ตรงกัน" });

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { Success = false, Message = "ไม่พบข้อมูล" });

            await _repository.UpdateAsync(log);
            return Ok(new { Success = true, Message = "อัปเดตสำเร็จ" });
        }

        // DELETE: api/MedicationLog/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { Success = false, Message = "ไม่พบข้อมูล" });

            await _repository.DeleteAsync(id);
            return Ok(new { Success = true, Message = "ลบสำเร็จ" });
        }
    }
}
