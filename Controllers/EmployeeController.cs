using GatePass.Models;
using GatePass.Services;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using static GatePass.Models.Visitor;

namespace GatePass.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly MongoDbService _mongoService;
        private readonly PdfService _pdfService;
        private readonly BarcodeService _barcodeService;
        private readonly SNSService _snsService;

        public EmployeeController(MongoDbService mongoService, PdfService pdfService, BarcodeService barcodeService, SNSService snsService)
        {
            _mongoService = mongoService;
            _pdfService = pdfService;
            _barcodeService = barcodeService;
            _snsService = snsService;
        }

        // GET: /Employee/Index
        public async Task<IActionResult> Index()
        {
            var employees = await _mongoService.GetAllEmployeesAsync();
            return View(employees);
        }

        // GET: /Employee/EmployeePass
        [HttpGet]
        public IActionResult EmployeePass()
        {
            return View();
        }

        // POST: /Employee/RequestBadge
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestBadge(NewEmployee employee, IFormFile EmployeeImage)
        {
            if (!ModelState.IsValid)
            {
                // Optionally add a message to the ModelState here
                return View("EmployeePass", employee);
            }

            // Process the file upload and save the image data in MongoDB
            if (EmployeeImage != null && EmployeeImage.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await EmployeeImage.CopyToAsync(memoryStream);
                    employee.ImageData = memoryStream.ToArray();
                    employee.ImageContentType = EmployeeImage.ContentType;
                }
            }

            // Save the new employee badge request to MongoDB
            await _mongoService.AddEmployeeBadgeRequestAsync(employee);
            return RedirectToAction("BadgeRequestedConfirmation");
        }

        // GET: /Employee/BadgeRequestedConfirmation
        public async Task<IActionResult> BadgeRequestedConfirmation()
        {
            var employees = await _mongoService.GetAllEmployeesAsync();
            return View(employees);
        }

        // POST: /Employee/UpdateStatus/{id}
        [HttpPost("UpdateStatus/{email}")]
        public async Task<IActionResult> UpdateStatus(string email, [FromBody] StatusUpdateRequest request)
        {
            var employee = await _mongoService.GetEmployeeByIdAsync(email);
            if (employee == null)
            {
                return NotFound(new { success = false, message = "Employee not found" });
            }

            bool statusChangedToIssued = request.Status == "issued" && employee.Status != "issued";

            employee.Status = request.Status;
            await _mongoService.UpdateEmployeeAsync(employee);

            // If status changed to "issued", send an SMS notification
            if (statusChangedToIssued)
            {
                try
                {
                    _snsService.SendSmsNotification(employee.PhoneNumber);
                    return Json(new { success = true, message = "Status updated and SMS sent." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = $"Status updated but SMS failed: {ex.Message}" });
                }
            }

            return Json(new { success = true, message = "Status updated." });
        }
    }
}