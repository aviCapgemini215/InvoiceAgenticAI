using UglyToad.PdfPig;

namespace InvoiceAgenticAI.Services
{
    public class PdfTextService
    {
        public string ExtractText(string pdfPath)
        {
            var text = "";

            using var document = PdfDocument.Open(pdfPath);

            foreach (var page in document.GetPages())
            {
                text += page.Text + "\n";
            }

            return text;
        }
    }
}
