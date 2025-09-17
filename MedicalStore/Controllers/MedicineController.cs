using MedicalStore.DBContext;
using MedicalStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MedicalStore.Controllers
{
    [Authorize]
    public class MedicineController : Controller
    {
        private readonly MyDbContext _context;
        private const int PageSize = 4; // items per page

        public MedicineController(MyDbContext context)
        {
            _context = context;
        }

        private bool TryGetUserId(out int userId)
        {
            userId = 0;
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return !string.IsNullOrEmpty(claim) && int.TryParse(claim, out userId);
        }

        // GET: /Medicine/Index
        public IActionResult Index(string search, int page = 1)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized();

            var query = _context.Medicines
                                .Where(m => m.UserId == userId);

            // Search by name
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m => m.Name.Contains(search));
            }

            // Pagination
            var totalItems = query.Count();
            var medicines = query
                            .OrderByDescending(m => m.DateAdded)
                            .Skip((page - 1) * PageSize)
                            .Take(PageSize)
                            .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / PageSize);
            ViewBag.Search = search;
            ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View(medicines);
        }

        // GET: /Medicine/Create
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Medicine medicine)
        {
            if (!ModelState.IsValid) return View(medicine);
            if (!TryGetUserId(out int userId)) return Unauthorized();

            if (_context.Medicines.Count(m => m.UserId == userId) >= 5)
            {
                ModelState.AddModelError("", "You can add a maximum of 5 medicines.");
                return View(medicine);
            }

            medicine.UserId = userId;
            medicine.DateAdded = DateTime.Now;

            _context.Medicines.Add(medicine);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Medicine added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Medicine/Edit/5
        public IActionResult Edit(int id)
        {
            if (!TryGetUserId(out int userId)) return Unauthorized();
            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id && m.UserId == userId);
            return medicine == null ? NotFound() : View(medicine);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Medicine medicine)
        {
            if (!ModelState.IsValid) return View(medicine);
            if (!TryGetUserId(out int userId)) return Unauthorized();

            var existing = _context.Medicines.FirstOrDefault(m => m.Id == medicine.Id && m.UserId == userId);
            if (existing == null) return NotFound();

            existing.Name = medicine.Name;
            existing.Stock = medicine.Stock;
            existing.Description = medicine.Description;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Medicine updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Medicine/Delete/5
        public IActionResult Delete(int id)
        {
            if (!TryGetUserId(out int userId)) return Unauthorized();
            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id && m.UserId == userId);
            return medicine == null ? NotFound() : View(medicine);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!TryGetUserId(out int userId)) return Unauthorized();
            var medicine = _context.Medicines.FirstOrDefault(m => m.Id == id && m.UserId == userId);
            if (medicine == null) return NotFound();

            _context.Medicines.Remove(medicine);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Medicine deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
