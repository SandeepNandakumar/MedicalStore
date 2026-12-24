using MedicalStore.DBContext;
using MedicalStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MedicalStore.Controllers
{
    // This controller displays sales history and records new sales.
    // This attribute requires users to sign in before accessing sales actions.
    [Authorize]
    public class SalesController : Controller
    {
        private readonly MedicalStoreContext _context;

        // ASP.NET Core provides the database context so the actions can read and save data.
        public SalesController(MedicalStoreContext context)
        {
            _context = context;
        }

        // Order by ascending ID so smaller sale IDs, such as ID 1, appear first.
        public async Task<IActionResult> Index()
        {
            // Load sales from the oldest ID to the newest ID for the history table.
            var sales = await _context.Sales
                .OrderBy(sale => sale.Id)
                .ToListAsync();

            // Load medicine IDs and names so the view can show a name for each sale.
            var medicineNames = await _context.Medicines
                .ToDictionaryAsync(medicine => medicine.Id, medicine => medicine.Name);
            ViewBag.MedicineNames = medicineNames;

            return View(sales);
        }

        // Display the form with medicines that currently have stock available.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadAvailableMedicinesAsync();
            return View();
        }

        // Receive the submitted sale, check it, then update the sale and stock records.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sale sale)
        {
            // These values are set by the server, so ignore validation errors for form values that should not be submitted.
            ModelState.Remove(nameof(sale.UnitPrice));
            ModelState.Remove(nameof(sale.TotalAmount));
            ModelState.Remove(nameof(sale.SaleDate));

            if (!ModelState.IsValid)
            {
                await LoadAvailableMedicinesAsync();
                return View(sale);
            }

            // Find the selected medicine so its price and available stock can be checked.
            var medicine = await _context.Medicines.FindAsync(sale.MedicineId);
            if (medicine == null)
            {
                ModelState.AddModelError(nameof(sale.MedicineId), "The selected medicine could not be found.");
                await LoadAvailableMedicinesAsync();
                return View(sale);
            }

            // Do not complete the sale if the requested amount exceeds the current stock.
            if (sale.QuantitySold > medicine.Quantity)
            {
                ModelState.AddModelError(nameof(sale.QuantitySold), "There is not enough stock for this sale.");
                await LoadAvailableMedicinesAsync();
                return View(sale);
            }

            // Use the current medicine price and calculate the sale total on the server.
            sale.UnitPrice = medicine.Price;
            sale.TotalAmount = sale.UnitPrice * sale.QuantitySold;
            sale.SaleDate = DateTime.Now;

            // Reduce the medicine stock and add the sale; one save writes both changes.
            medicine.Quantity -= sale.QuantitySold;
            await _context.Sales.AddAsync(sale);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sale recorded successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Fill the dropdown with medicine names and stock counts, while keeping each medicine ID as its value.
        private async Task LoadAvailableMedicinesAsync()
        {
            var availableMedicines = await _context.Medicines
                .Where(medicine => medicine.Quantity > 0)
                .ToListAsync();

            // Build the text shown in each option, for example: "Paracetamol - Stock: 43".
            var medicineOptions = availableMedicines.Select(medicine => new
            {
                medicine.Id,
                DisplayText = $"{medicine.Name} - Stock: {medicine.Quantity}"
            });

            ViewBag.MedicineId = new SelectList(medicineOptions, "Id", "DisplayText");
        }
    }
}
