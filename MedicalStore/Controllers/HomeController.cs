using System.Diagnostics;
using MedicalStore.DBContext;
using MedicalStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalStore.Controllers
{
    // This attribute requires users to sign in before accessing HomeController actions.
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MedicalStoreContext _context;

        // ASP.NET Core provides the logger and database context through dependency injection.
        public HomeController(ILogger<HomeController> logger, MedicalStoreContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Load summary counts from the database for the Home view.
        public async Task<IActionResult> Index()
        {
            // Count all medicine records and those with five or fewer units in stock.
            ViewBag.TotalMedicines = await _context.Medicines.CountAsync();
            ViewBag.LowStockCount = await _context.Medicines
                .CountAsync(medicine => medicine.Quantity <= 5);

            // Count medicines whose expiry date is before today, and count recorded sales.
            ViewBag.ExpiredCount = await _context.Medicines
                .CountAsync(medicine => medicine.ExpiryDate < DateTime.Today);
            ViewBag.TotalSales = await _context.Sales.CountAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
