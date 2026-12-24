using MedicalStore.DBContext;
using System.Linq;
using MedicalStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalStore.Controllers
{
    // This controller handles web requests for displaying and adding medicines.
    // This attribute requires users to sign in before accessing medicine actions.
    [Authorize]
    public class MedicineController : Controller
    {
        private readonly MedicalStoreContext _context;

        // ASP.NET Core provides the database context here so actions can work with medicine records.
        public MedicineController(MedicalStoreContext context)
        {
            _context = context;
        }

        // The optional search term can be provided in the URL to find medicines by name or category.
        public async Task<IActionResult> Index(string? searchString = null)
        {
            // Load the complete inventory first so search filtering does not hide low-stock medicines.
            var allMedicines = await _context.Medicines.ToListAsync();

            // Find medicines with five or fewer items, then pass their count and names to the view.
            var lowStockMedicines = allMedicines
                .Where(medicine => medicine.Quantity <= 5)
                .ToList();
            ViewBag.LowStockCount = lowStockMedicines.Count;
            ViewBag.LowStockNames = lowStockMedicines
                .Select(medicine => medicine.Name)
                .ToList();

            // Compare expiry dates using calendar dates, not the time portion of each value.
            var today = DateTime.Today;
            var expiringSoonLimit = DateTime.Today.AddDays(30);

            // A medicine is expired when its expiry date is before today.
            var expiredMedicines = allMedicines
                .Where(medicine => medicine.ExpiryDate.Date < today)
                .ToList();
            ViewBag.ExpiredCount = expiredMedicines.Count;
            ViewBag.ExpiredNames = expiredMedicines
                .Select(medicine => medicine.Name)
                .ToList();

            // Include today through the 30-day limit; the lower bound excludes expired medicines.
            var expiringSoonMedicines = allMedicines
                .Where(medicine => medicine.ExpiryDate.Date >= today &&
                                   medicine.ExpiryDate.Date <= expiringSoonLimit)
                .ToList();
            ViewBag.ExpiringSoonCount = expiringSoonMedicines.Count;
            ViewBag.ExpiringSoonNames = expiringSoonMedicines
                .Select(medicine => medicine.Name)
                .ToList();

            // Keep the full list unless a search term is provided; then filter it by name or category.
            var medicinesToDisplay = allMedicines;
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var searchTerm = searchString.Trim();
                // Keep the existing database search behavior and load only matching rows for the table.
                medicinesToDisplay = await _context.Medicines
                    .Where(medicine =>
                        medicine.Name.Contains(searchTerm) || medicine.Category.Contains(searchTerm))
                    .ToListAsync();
            }

            // The view receives filtered medicines for the table and full-inventory low-stock details in ViewBag.
            return View(medicinesToDisplay);
        }

        // GET displays the empty form; it does not save a medicine.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST handles the form submission and attempts to add the submitted medicine.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine medicine)
        {
            // Check the submitted values against the validation rules on the Medicine model.
            if (!ModelState.IsValid)
            {
                // Return the same view so the submitted values and validation messages are shown.
                return View(medicine);
            }

            // AddAsync tracks the new medicine; SaveChangesAsync writes it to the database.
            await _context.Medicines.AddAsync(medicine);
            await _context.SaveChangesAsync();

            // TempData keeps this message for the next request, so Index can show it after the redirect.
            TempData["SuccessMessage"] = "Medicine added successfully!";

            // Redirect to the list so refreshing the page will not resubmit the form.
            return RedirectToAction(nameof(Index));
        }

        // GET shows the details page for one medicine.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // Look up the medicine using its ID in the database.
            var medicine = await _context.Medicines.FindAsync(id);

            // Return a 404 response if there is no medicine with this ID.
            if (medicine == null)
            {
                return NotFound();
            }

            // Pass the found medicine to the Details view so it can display its values.
            return View(medicine);
        }

        // GET displays the confirmation page without deleting the medicine.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // Find the medicine so the confirmation page can show which record will be deleted.
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        // POST runs only after the user submits the Delete confirmation form.
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Find the selected medicine again before removing it from the database.
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
            {
                return NotFound();
            }

            // Mark the medicine for removal, then save the change to the database.
            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Medicine deleted successfully!";

            // Return to the inventory list after the deletion is saved.
            return RedirectToAction(nameof(Index));
        }

        // GET finds a medicine by ID and displays it in the Edit form.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // FindAsync uses the medicine's primary key to search the database.
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        // POST checks and saves the values submitted from the Edit form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine)
        {
            // Make sure the route ID matches the ID in the submitted model.
            if (id != medicine.Id)
            {
                return NotFound();
            }

            // Return the submitted values and validation messages if any values are invalid.
            if (!ModelState.IsValid)
            {
                return View(medicine);
            }

            try
            {
                // Mark the medicine as changed, then save those changes to the database.
                _context.Medicines.Update(medicine);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If another request removed this medicine, it can no longer be edited.
                if (!await MedicineExistsAsync(medicine.Id))
                {
                    return NotFound();
                }

                throw;
            }

            TempData["SuccessMessage"] = "Medicine updated successfully!";

            // Return to the list after the changes are saved.
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MedicineExistsAsync(int id)
        {
            return await _context.Medicines.AnyAsync(medicine => medicine.Id == id);
        }
    }
}
