using HospitalManagement.BLL.Services;
using HospitalManagement.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HospitalsController : ControllerBase
    {
        private readonly HospitalService _service;
        public HospitalsController(HospitalService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) =>
            Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create(Hospital hospital)
        {
            await _service.CreateAsync(hospital);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(Hospital hospital)
        {
            await _service.UpdateAsync(hospital);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
