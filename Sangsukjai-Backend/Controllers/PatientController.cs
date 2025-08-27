using API.DTOs;
using DBAC.Models;
using DBAC.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Sangsukjai_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _patientRepository;

        public PatientController(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        // GET: api/patient/getall
        [HttpGet("getall")]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _patientRepository.GetAllAsync();
            return Ok(new { Success = true, Data = patients });
        }

        // GET: api/patient/getbyid?id=5
        [HttpGet("getbyid")]
        public async Task<IActionResult> GetPatientById([FromQuery] int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound(new { Success = false, Message = "Patient not found" });
            }
            return Ok(new { Success = true, Data = patient });
        }

        // GET: api/patient/getwithkin?id=5
        [HttpGet("getwithkin")]
        public async Task<IActionResult> GetPatientWithKin([FromQuery] decimal id)
        {
            var patient = await _patientRepository.GetByIdWithKinContactAsync(id);
            if (patient == null)
            {
                return NotFound(new { Success = false, Message = "Patient not found" });
            }
            return Ok(new { Success = true, Data = patient });
        }

        // POST: api/patient/create
        [HttpPost("create")]
        public async Task<IActionResult> CreatePatient([FromBody] Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { Success = false, Errors = ModelState.Values.SelectMany(v => v.Errors) });
            }

            var id = await _patientRepository.AddAsync(patient);
            return CreatedAtAction(nameof(GetPatientById), new { id },
                   new { Success = true, Message = "Patient created", Data = patient });
        }

        // PUT: api/patient/update?id=5
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePatient([FromQuery] int id, [FromBody] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return BadRequest(new { Success = false, Message = "ID mismatch" });
            }

            await _patientRepository.UpdateAsync(patient);
            return Ok(new { Success = true, Message = "Patient updated" });
        }

        // DELETE: api/patient/delete?id=5
        [HttpDelete("delete")]
        public async Task<IActionResult> DeletePatient([FromQuery] int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound(new { Success = false, Message = "Patient not found" });
            }

            await _patientRepository.DeleteAsync(id);
            return Ok(new { Success = true, Message = "Patient deleted" });
        }

        // GET: api/patient/getpaginated?skip=0&take=10
        [HttpGet("getpaginated")]
        public async Task<IActionResult> GetPaginatedPatients(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 10)
        {
            var patients = await _patientRepository.GetPaginatedAsync(skip, take);
            return Ok(new
            {
                Success = true,
                Data = patients,
                Pagination = new
                {
                    Skip = skip,
                    Take = take,
                    Total = await _patientRepository.GetTotalCountAsync()
                }
            });
        }

        // GET: api/patient/getpaginatedwithkin?skip=0&take=10
        [HttpGet("getpaginatedwithkin")]
        public async Task<IActionResult> GetPaginatedPatientsWithKin(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 10)
        {
            var patients = await _patientRepository.GetPatientWithKinContactPaginatedAsync(skip, take);
            return Ok(new
            {
                Success = true,
                Data = patients,
                Pagination = new
                {
                    Skip = skip,
                    Take = take,
                    Total = await _patientRepository.GetTotalCountAsync()
                }
            });
        }

        // GET: api/patient/getfiltered?skip=0&take=10&filter={...}
        [HttpGet("getfiltered")]
        public async Task<IActionResult> GetFilteredPatients(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 10,
            [FromQuery] string filter = "")
        {
            var patients = await _patientRepository.GetPatientWithKinContactFilterPaginatedAsync(skip, take, filter);
            return Ok(new
            {
                Success = true,
                Data = patients,
                Pagination = new
                {
                    Skip = skip,
                    Take = take,
                    Total = await _patientRepository.GetFilteredTotalCountAsync(filter)
                }
            });
        }
    }
}