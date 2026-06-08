using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkiaSharp;
using ZXing;
using ZXing.SkiaSharp;
using System;
using System.IO;
using GatePass.Models;

namespace GatePass.Controllers
{
    public class QRScannerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ScanQRCode(string base64Image)
        {
            if (string.IsNullOrEmpty(base64Image))
                return Json(new { success = false, message = "No image received" });

            try
            {
                // Convert Base64 to byte array
                byte[] imageBytes = Convert.FromBase64String(base64Image.Split(',')[1]);

                // Load image into SKBitmap
                using SKBitmap skBitmap = SKBitmap.Decode(imageBytes);

                if (skBitmap == null)
                    return Json(new { success = false, message = "Failed to create image from base64 data" });

                // Decode QR Code using ZXing for SkiaSharp
                var reader = new BarcodeReader
                {
                    AutoRotate = true,
                    Options = new ZXing.Common.DecodingOptions { TryHarder = true }
                };

                var result = reader.Decode(skBitmap);
                if (result != null)
                {
                    var visitor = JsonConvert.DeserializeObject<Visitor>(result.Text);
                    return Json(new { success = true, visitor });
                }

                return Json(new { success = false, message = "No QR code detected" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error processing image: " + ex.Message });
            }
        }
    }

   
}
