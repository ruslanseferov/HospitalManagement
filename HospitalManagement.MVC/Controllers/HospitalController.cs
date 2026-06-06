using HospitalManagement.BLL.Services;
using HospitalManagement.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.MVC.Controllers
{
    public class HospitalController : Controller
    {
        private readonly HospitalService _service;
        public HospitalController(HospitalService service) => _service = service;

        public async Task<IActionResult> Index() =>
            View(await _service.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Hospital hospital)
        {
            await _service.CreateAsync(hospital);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id) =>
            View(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Edit(Hospital hospital)
        {
            await _service.UpdateAsync(hospital);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id) =>
            View(await _service.GetByIdAsync(id));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
