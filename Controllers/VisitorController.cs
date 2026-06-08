using GatePass.Models;
using GatePass.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using static GatePass.Models.Visitor;

namespace GatePass.Controllers
{
    public class VisitorController : Controller
    {
        private readonly MongoDbService _mongoService;
        private readonly BarcodeService _barcodeService;
        private readonly PdfService _pdfService;

        public VisitorController(MongoDbService mongoService, BarcodeService barcodeService, PdfService pdfService)
        {
            _mongoService = mongoService;
            _barcodeService = barcodeService;
            _pdfService = pdfService;
        }

        // List all visitors
        public async Task<IActionResult> Index()
        {
            var visitors = await _mongoService.GetAllVisitorsAsync();
            return View(visitors);
        }

        // Display visitor entry form
        public IActionResult Create()
        {
            return View();
        }

        // Process form submission and add visitor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Visitor visitor)
        {
            if (!ModelState.IsValid)
            {
                return View(visitor);
            }

            if (string.IsNullOrWhiteSpace(visitor.PhoneNumber))
            {
                ModelState.AddModelError("", "Phone Number is required for QR code generation.");
                return View(visitor);
            }

            // Generate QR code
            visitor.Barcode = _barcodeService.GenerateQRCode(visitor.PhoneNumber);

            // Save visitor in MongoDB
            await _mongoService.AddVisitorAsync(visitor);

            return RedirectToAction(nameof(Index));
        }

        // Generate and download visitor slip (PDF)
        public async Task<IActionResult> Details(string id)
        {
            var visitors = await _mongoService.GetAllVisitorsAsync();
            var visitor = visitors.FirstOrDefault(v => v.Id == id);

            if (visitor == null)
            {
                return NotFound();
            }

            var pdfData = _pdfService.GenerateVisitorSlip(visitor);
            return File(pdfData, "application/pdf", $"{visitor.FullName}_GatePass.pdf");
        }

        // Update the visitor status (e.g., from Active to Inactive)
        [HttpPost("UpdateStatus/{id}")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] StatusUpdateRequest request)
        {
            var employee = await _mongoService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound(new { success = false, message = "Employee not found" });
            }

            employee.Status = request.Status;
            await _mongoService.UpdateEmployeeAsync(employee);

            return Json(new { success = true });
            // Alternatively, you could use:
            // return Ok(new { success = true });
        }
    }
    }