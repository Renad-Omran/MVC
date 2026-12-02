using Demo.DAL.Models;
using Demo.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    // https://localhost:7058/Departments  =>  https://localhost:7058/Departments/Index
    public class DepartmentsController : Controller
    {
        private const int PageSize = 10;
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _departmentService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            var result = await _departmentService.CreateAsync(department);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(department);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, Department department)
        {
            if (id != department.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _departmentService.UpdateAsync(department);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        public async Task<IActionResult> Delete(int? id)
            => await DepartmentControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _departmentService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> DepartmentControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _departmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
