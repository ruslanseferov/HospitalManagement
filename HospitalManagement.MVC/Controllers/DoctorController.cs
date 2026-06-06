using HospitalManagement.BLL.Services;
using HospitalManagement.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagement.MVC.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DoctorService _service;
        private readonly HospitalService _hospitalService;
        private readonly DepartmentService _departmentService;

        public DoctorController(DoctorService service, HospitalService hospitalService, DepartmentService departmentService)
        {
            _service = service;
            _hospitalService = hospitalService;
            _departmentService = departmentService;
        }

        public async Task<IActionResult> Index() =>
            View(await _service.GetAllAsync());

        public async Task<IActionResult> Create()
        {
            ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllAsync(), "Id", "Name");
            ViewBag.Departments = new SelectList(await _departmentService.GetAllAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            await _service.CreateAsync(doctor);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllAsync(), "Id", "Name");
            ViewBag.Departments = new SelectList(await _departmentService.GetAllAsync(), "Id", "Name");
            return View(await _service.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            await _service.UpdateAsync(doctor);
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
