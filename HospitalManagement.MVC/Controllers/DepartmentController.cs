using HospitalManagement.BLL.Services;
using HospitalManagement.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagement.MVC.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DepartmentService _service;
        private readonly HospitalService _hospitalService;

        public DepartmentController(DepartmentService service, HospitalService hospitalService)
        {
            _service = service;
            _hospitalService = hospitalService;
        }

        public async Task<IActionResult> Index() =>
            View(await _service.GetAllAsync());

        public async Task<IActionResult> Create()
        {
            ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            await _service.CreateAsync(department);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllAsync(), "Id", "Name");
            return View(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Department department)
        {
            await _service.UpdateAsync(department);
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