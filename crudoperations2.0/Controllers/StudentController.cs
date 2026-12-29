using crudoperations2._0.Data;
using crudoperations2._0.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace crudoperations2._0.Controllers
{
    public class StudentController(IStudentRepository repository, ILogger<StudentController> logger) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, CancellationToken cancellationToken)
        {
            ViewData["SearchTerm"] = searchTerm?.Trim() ?? string.Empty;

            try
            {
                var students = await repository.GetAllAsync(searchTerm, cancellationToken);
                return View(students);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading students.");
                TempData["ErrorMessage"] = "Unable to connect to the database. Please verify SQL Server is running and try again.";
                return View(Array.Empty<StudentModel>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id, cancellationToken);
                if (student is null)
                {
                    return NotFound();
                }

                return View(student);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Database error while loading student {StudentId}.", id);
                TempData["ErrorMessage"] = "Unable to load student details right now.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StudentModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentModel student, CancellationToken cancellationToken)
        {
            TrimFields(student);

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                student.Id = await repository.CreateAsync(student, cancellationToken);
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
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id, cancellationToken);
                if (student is null)
                {
                    return NotFound();
                }

                return View(student);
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
        public async Task<IActionResult> Edit(int id, StudentModel student, CancellationToken cancellationToken)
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
                var updated = await repository.UpdateAsync(student, cancellationToken);
                if (!updated)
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
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var student = await repository.GetByIdAsync(id, cancellationToken);
                if (student is null)
                {
                    return NotFound();
                }

                return View(student);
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
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var existing = await repository.GetByIdAsync(id, cancellationToken);
                if (existing is null)
                {
                    return NotFound();
                }

                await repository.DeleteAsync(id, cancellationToken);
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
            student.Name = student.Name?.Trim() ?? string.Empty;
            student.Department = student.Department?.Trim() ?? string.Empty;
            student.Class = student.Class?.Trim() ?? string.Empty;
        }
    }
}
