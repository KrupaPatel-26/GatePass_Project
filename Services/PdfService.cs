using GatePass.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Text.Json;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using SkiaSharp;
using iTextSharp.text.pdf.draw;

namespace GatePass.Services
{
    public class PdfService
    {
        public byte[] GenerateVisitorSlip(Visitor visitor)
        {
            try
            {
                using var stream = new MemoryStream();
                // Create a document with A4 size and defined margins
                Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                BaseColor darkBlue = new BaseColor(0, 0, 142);


                // Define Font Styles
                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20, darkBlue);
                Font labelFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.DarkGray);
                Font valueFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.Black);
                Font instructionFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.DarkGray);
                // Optional: Header font for section headers
                Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, BaseColor.Black);

                // Create a two-column table for the header
                PdfPTable headerTable = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                headerTable.SetWidths(new float[] { 50, 50 });

                // Left cell for the logo
                PdfPCell logoCell = new PdfPCell
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };

                // Load and add the company logo (scaled to 100x90)
                string logoPath = @"D:\Final Year projects\GatePass\wwwroot\l&t.png";
                if (File.Exists(logoPath))
                {
                    Image companyLogo = Image.GetInstance(logoPath);
                    companyLogo.ScaleAbsolute(100f, 90f);
                    logoCell.AddElement(companyLogo);
                }
                headerTable.AddCell(logoCell);

                // Right cell for the header text
                PdfPCell headerCell = new PdfPCell
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };

                Paragraph mainHeader = new Paragraph("L&T Knowledge City SEZ(IT/ITES)", titleFont)
                {
                    SpacingBefore = 10f,
                    SpacingAfter = 10f,
                    Alignment = Element.ALIGN_RIGHT
                };
                headerCell.AddElement(mainHeader);
                headerTable.AddCell(headerCell);

                // Add the header table to the document
                doc.Add(headerTable);


                // Add a horizontal line after the logo
                LineSeparator line = new LineSeparator(0.5f, 100, BaseColor.LightGray, Element.ALIGN_CENTER, -2);
                Paragraph lineParagraph = new Paragraph(new Chunk(line))
                {
                    SpacingBefore = 10f  // Adjust this value to add more space above the line
                };
                doc.Add(lineParagraph);



                Paragraph mainsubHeader = new Paragraph("Visitor Gate Pass", headerFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 10f,
                    SpacingAfter = 10f
                };
                doc.Add(mainsubHeader);

              

                // Create a main table with 2 columns to hold nested tables for visitor details (4 rows total, 2 per column)
                PdfPTable mainDetailsTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10f,
                    SpacingAfter = 20f,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                mainDetailsTable.SetWidths(new float[] { 50, 50 });

                // Left nested table: 4 rows (Visitor Name, Department, Arrival Time, Email)
                PdfPTable leftTable = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                leftTable.SetWidths(new float[] { 40, 60 });
                AddTableRow(leftTable, "Visitor's Name:", visitor.FullName, labelFont, valueFont);
                AddTableRow(leftTable, "Department:", visitor.Department, labelFont, valueFont);
                AddTableRow(leftTable, "Check-In Time:", visitor.ArrivalTime.ToString(), labelFont, valueFont);
                AddTableRow(leftTable, "Email:", visitor.Email, labelFont, valueFont);

                // Right nested table: 4 rows (Phone, SBU / Unit, Employee To Meet, Purpose)
                PdfPTable rightTable = new PdfPTable(2)
                {
                    WidthPercentage = 100
                };
                rightTable.SetWidths(new float[] { 40, 60 });
                AddTableRow(rightTable, "Phone:", visitor.PhoneNumber, labelFont, valueFont);
                AddTableRow(rightTable, "SBU / Unit:", visitor.SbuUnit, labelFont, valueFont);
                AddTableRow(rightTable, "Employee To Meet:", visitor.EmployeeToMeet, labelFont, valueFont);
                AddTableRow(rightTable, "Purpose:", visitor.Purpose, labelFont, valueFont);

                // Wrap nested tables in cells with thin, light borders
                PdfPCell leftCell = new PdfPCell(leftTable)
                {
                    BorderWidth = 0.5f,
                    BorderColor = BaseColor.LightGray,
                    Padding = 5f,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };
                PdfPCell rightCell = new PdfPCell(rightTable)
                {
                    BorderWidth = 0.5f,
                    BorderColor = BaseColor.LightGray,
                    Padding = 5f,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };
                mainDetailsTable.AddCell(leftCell);
                mainDetailsTable.AddCell(rightCell);
                doc.Add(mainDetailsTable);

                // Generate and Add QR Code (center aligned)
                Image imgQRCode = GenerateQRCode(visitor);
                if (imgQRCode != null)
                {
                    imgQRCode.ScaleToFit(150, 150);
                    imgQRCode.Alignment = Element.ALIGN_CENTER;
                    doc.Add(imgQRCode);
                }

                // Add Signature Table
                PdfPTable signatureTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 30f,
                    SpacingAfter = 30f,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                signatureTable.SetWidths(new float[] { 50, 50 });
                PdfPCell employeeCell = new PdfPCell(new Phrase("Employee In Charge Signature: __________________________", valueFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    PaddingTop = 30f,
                    PaddingBottom = 30f
                };
                signatureTable.AddCell(employeeCell);
                PdfPCell visitorCell = new PdfPCell(new Phrase("Visitor Signature: __________________________", valueFont))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    PaddingTop = 30f,
                    PaddingBottom = 30f
                };
                signatureTable.AddCell(visitorCell);
                doc.Add(signatureTable);

                // Add Instructions at the end
                Paragraph instructions = new Paragraph(
                    "Instructions:\n" +
                    "1. This Visitor Pass is valid for entry into specified office blocks only.\n" +
                    "2. Visitor must show the pass to the security officer on duty and scan the QR Code at the office block entrance.\n" +
                    "3. Visitor must take a sign from the concerned person inside the office and their sign at the time of exit.\n" +
                    "4. Visitor must hand over this pass to the security officer on exit.\n" +
                    "5. If any misuse of this Gate Pass is found, strict action will be taken against the person.",
                    instructionFont)
                {
                    Alignment = Element.ALIGN_LEFT,
                    SpacingBefore = 40f
                };
                doc.Add(instructions);

                doc.Close();
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating visitor slip: {ex.Message}");
                return null;
            }
        }

        private void AddTableRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont))
            {
                Border = Rectangle.NO_BORDER,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT
            };

            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont))
            {
                Border = Rectangle.NO_BORDER,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_LEFT
            };

            table.AddCell(labelCell);
            table.AddCell(valueCell);
        }

        private Image GenerateQRCode(Visitor visitor)
        {
            try
            {
                string qrData = JsonSerializer.Serialize(new
                {
                    visitor.FullName,
                    visitor.Department,
                    visitor.ArrivalTime,
                    visitor.Email,
                    visitor.PhoneNumber,
                    visitor.SbuUnit,
                    visitor.EmployeeToMeet,
                    visitor.Purpose,
                });

                var qrCodeWriter = new ZXing.SkiaSharp.BarcodeWriter
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new EncodingOptions { Width = 150, Height = 150 }
                };

                using SKBitmap bitmap = qrCodeWriter.Write(qrData);
                using SKImage img = SKImage.FromBitmap(bitmap);
                using SKData encoded = img.Encode(SKEncodedImageFormat.Png, 100);

                return Image.GetInstance(encoded.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating QR Code: {ex.Message}");
                return null;
            }
        }
    }
}
