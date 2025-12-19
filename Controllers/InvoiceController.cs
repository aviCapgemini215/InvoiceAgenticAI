using InvoiceAgenticAI.Agents;
using InvoiceAgenticAI.Data;
using InvoiceAgenticAI.Models;
using InvoiceAgenticAI.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace InvoiceAgenticAI.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly PdfTextService _pdf;
        private readonly OpenAiInvoiceExtractor _ai;

        private readonly OcrService _ocr;
       // private readonly InvoiceAiAgent _ai;
       // private readonly RetryAgent _retry;
        private readonly ConfidenceAgent _confidence;
        private readonly HumanReviewAgent _review;
        private readonly AppDbContext _db;

        public InvoiceController(
            PdfTextService pdf,
            OpenAiInvoiceExtractor ai, AppDbContext db)
        {
            _pdf = pdf;
            _ai = ai;
            _db = db;
        }
        //public InvoiceController(
        //     PdfTextService pdf,
        //   OcrService ocr,
        //   OpenAiInvoiceExtractor ai,
        //   ConfidenceAgent confidence,
        //   HumanReviewAgent review,
        //   AppDbContext db)
        //{
        //    _pdf = pdf;
        //    _ocr = ocr;
        //    _ai = ai;
        //    _confidence = confidence;
        //    _review = review;
        //    _db = db;
        //}
        //public async Task<IActionResult> Process()
        //{
        //    var pdfPath = "wwwroot/uploads/Sample.pdf";

        //    var text = _pdf.ExtractText(pdfPath);

        //    if (string.IsNullOrWhiteSpace(text))
        //        return Content("No text found in PDF");
        //    DynamicInvoiceResult openAiChatCompletionResponse = new DynamicInvoiceResult();
        //    openAiChatCompletionResponse = await _ai.ExtractAsync(text);
        //    var settings = new JsonSerializerSettings
        //    {
        //        StringEscapeHandling = StringEscapeHandling.Default
        //    };

        //    string result = JsonConvert.SerializeObject(
        //        openAiChatCompletionResponse,
        //        Formatting.Indented,
        //        settings
        //    );
        //    var json = openAiChatCompletionResponse.FieldSelectionVm.ToString();
        //    Console.WriteLine(result);
        //    FieldSelectionVm fieldSelectionVm = new FieldSelectionVm();
        //    fieldSelectionVm= JsonConvert.DeserializeObject<FieldSelectionVm>(json);
        //    if (openAiChatCompletionResponse.Confidence < 0.90)
        //        return View("HumanReview", openAiChatCompletionResponse);

        //    return Json("result.Fields : "+ result.Replace("\\u0022", "\"")
        //        .Replace("\\r\\n", "")
        //        .Trim());
        //}



       


        //public IActionResult Test()
        //{
        //    var pdfPath = Path.Combine(
        //        Directory.GetCurrentDirectory(),
        //        "wwwroot",
        //        "uploads",
        //        "Sample.pdf"
        //    );

        //    var invoiceNo = _ocr.ExtractInvoiceNumber(pdfPath);

        //    return Content(
        //        invoiceNo == null
        //            ? "Invoice number NOT found"
        //            : $"Invoice Number: {invoiceNo}"
        //    );
        //}
        public IActionResult Index()
        {
            var invoices = _db.InvoiceDocuments
                              .OrderByDescending(x => x.InvoiceNumber)
                              .ToList();

            return View(invoices);
        }
        // GET
        public IActionResult SelectFields()
        {
            return View();
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> SelectFields(
            IFormFile file,
            FieldSelectionVm vm)
        {
            //var fields = new List<string>();
            //if (vm.invoice_number) fields.Add("Invoice No");
            //if (vm.Date) fields.Add("InvoiceDate");
            //if (vm.Total) fields.Add("TotalAmount");
            //if (vm.Items) fields.Add("Items");
            var path = Path.Combine("Uploads", file.FileName);
            Directory.CreateDirectory("Uploads");

            using (var fs = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(fs);

           // var pdfPath = "wwwroot/uploads/Sample.pdf";

            var text = _pdf.ExtractText(path);

            if (string.IsNullOrWhiteSpace(text))
                return Content("No text found in PDF");
            DynamicInvoiceResult openAiChatCompletionResponse = new DynamicInvoiceResult();
            openAiChatCompletionResponse = await _ai.ExtractAsync(text);
            var settings = new JsonSerializerSettings
            {
                StringEscapeHandling = StringEscapeHandling.Default
            };

            string result = JsonConvert.SerializeObject(
                openAiChatCompletionResponse,
                Formatting.Indented,
                settings
            );
            var json = openAiChatCompletionResponse.FieldSelectionVm.ToString();
            Console.WriteLine(result);
            FieldSelectionVm fieldSelectionVm = new FieldSelectionVm();
            fieldSelectionVm = JsonConvert.DeserializeObject<FieldSelectionVm>(json);
            if (openAiChatCompletionResponse.Confidence < 0.90)
                return View("HumanReview", openAiChatCompletionResponse);

            //return Json("result.Fields : " + result.Replace("\\u0022", "\"")
            //    .Replace("\\r\\n", "")
            //    .Trim());
           

            //var invoice = await _retry.ExecuteAsync(async () =>
            //{
            //    var text = _ocr.ExtractInvoiceNumber(path);
            //    return await _ai.ExtractAsync(text, fields);
            //});

            //var confidence = _confidence.Calculate(invoice, fields);
            //var status = _review.Decide(confidence);

            var doc = new InvoiceDocument
            {
                InvoiceNumber = Convert.ToString(fieldSelectionVm.invoice_number),
                InvoiceDate = Convert.ToDateTime(fieldSelectionVm.Date),
                ConfidenceScore = openAiChatCompletionResponse.Confidence,
                ReviewStatus = "ok",
                RequiredFields = string.Join(",", openAiChatCompletionResponse.FieldSelectionVm.ToString()),
                InvoiceJson = Newtonsoft.Json.JsonConvert.SerializeObject(openAiChatCompletionResponse)
            };

            _db.InvoiceDocuments.Add(doc);
            await _db.SaveChangesAsync();

            // 🔴 Redirect to Result page with ID
            return RedirectToAction("Result", new { id = doc.Id });
        }

        // RESULT PAGE
        public IActionResult Result(int id)
        {
            var doc = _db.InvoiceDocuments.FirstOrDefault(x => x.Id == id);
            if (doc == null) return NotFound();

            return View(doc);
        }
    }


}

