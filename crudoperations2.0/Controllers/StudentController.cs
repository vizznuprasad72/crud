using crudoperations2._0.Data;
using crudoperations2._0.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace crudoperations2._0.Controllers
{
    public class StudentController(StudentRepository repository, ILogger<StudentController> logger) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm)
        {
            ViewData["SearchTerm"] = searchTerm?.Trim() ?? string.Empty;

            try
            {
                return View(await repository.GetAllAsync(searchTerm));
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading students.");
                TempData["ErrorMessage"] = "Unable to connect to the database. Please verify SQL Server is running and try again.";
                return View(new List<StudentModel>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id);
                return student is null ? NotFound() : View(student);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading student {StudentId}.", id);
                TempData["ErrorMessage"] = "Unable to load student details right now.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Create() => View(new StudentModel());

        [HttpPost]
       
        public async Task<IActionResult> Create(StudentModel student)
        {
            TrimFields(student);
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                await repository.CreateAsync(student);
                TempData["SuccessMessage"] = $"Student \"{student.Name}\" was added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while creating student.");
                ModelState.AddModelError(string.Empty, "Could not save the student record. Please try again.");
                return View(student);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id);
                return student is null ? NotFound() : View(student);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading student {StudentId} for edit.", id);
                TempData["ErrorMessage"] = "Unable to load the student record for editing.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentModel student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            TrimFields(student);
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                if (!await repository.UpdateAsync(student))
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Student \"{student.Name}\" was updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while updating student {StudentId}.", id);
                ModelState.AddModelError(string.Empty, "Could not update the student record. Please try again.");
                return View(student);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id);
                return student is null ? NotFound() : View(student);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading student {StudentId} for delete.", id);
                TempData["ErrorMessage"] = "Unable to load the student record for deletion.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var existing = await repository.GetByIdAsync(id);
                if (existing is null || !await repository.DeleteAsync(id))
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Student \"{existing.Name}\" was deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while deleting student {StudentId}.", id);
                TempData["ErrorMessage"] = "Could not delete the student record. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        private static void TrimFields(StudentModel student)
        {
            student.Name = student.Name.Trim();
            student.Department = student.Department.Trim();
            student.Class = student.Class.Trim();
        }
    }
}
