using System;
using System.IO;
using ZXing;
using ZXing.SkiaSharp;
using SkiaSharp;

namespace GatePass.Services
{
    public class BarcodeService
    {
        public string GenerateQRCode(string data)
        {
            var qrCodeWriter = new ZXing.SkiaSharp.BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE, 
                Options = new ZXing.Common.EncodingOptions { Width = 250, Height = 250 } // Square dimensions for QR code
            };

            using SKBitmap bitmap = qrCodeWriter.Write(data);
            using SKImage img = SKImage.FromBitmap(bitmap);
            using SKData encoded = img.Encode(SKEncodedImageFormat.Png, 100);
            return Convert.ToBase64String(encoded.ToArray()); // Return as Base64 string
        }
    }
}
