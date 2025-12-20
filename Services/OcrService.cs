using PdfiumViewer;
using Tesseract;
using System.Text.RegularExpressions;

namespace InvoiceAgenticAI.Services
{
    public class OcrService
    {
        public string ExtractInvoiceNumber(string pdfPath)
        {
            var imagePath = ConvertPdfToImage(pdfPath);
            var ocrText = RunOcr(imagePath);
            return ExtractInvoiceFromText(ocrText) ?? "NOT FOUND";
        }

        // PDF → IMAGE (HIGH DPI)
        private string ConvertPdfToImage(string pdfPath)
        {
            using var pdf = PdfDocument.Load(pdfPath);

            using var image = pdf.Render(
                page: 0,
                dpiX: 400,   // 🔴 Higher DPI = better OCR
                dpiY: 400,
                forPrinting: true
            );

            var imagePath = Path.ChangeExtension(pdfPath, ".png");
            image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);

            return imagePath;
        }

        // OCR FULL IMAGE (NO CROPPING)
        public string RunOcr(string imagePath)
        {
            var tessPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "tessdata"
            );

            using var engine = new TesseractEngine(
                tessPath,
                "eng",
                EngineMode.LstmOnly
            );

            engine.SetVariable(
                "tessedit_char_whitelist",
                "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-/:"
            );

            using var img = Pix.LoadFromFile(imagePath);
            using var page = engine.Process(img, PageSegMode.Auto);

            return page.GetText();
        }

        // FUZZY EXTRACTION (OCR-TOLERANT)
        private string ExtractInvoiceFromText(string text)
        {
            var lines = text.Split(
                '\n',
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (var line in lines)
            {
                var lower = line.ToLower();

                // OCR often misreads "invoice" as "invoica", "invoic"
                if (lower.Contains("invoic") || lower.Contains("inv"))
                {
                    var match = Regex.Match(
                        line,
                        @"[A-Z0-9\-\/]{4,}"
                    );

                    if (match.Success)
                        return match.Value;
                }
            }

            return null;
        }
      
    }

}
