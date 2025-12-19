using InvoiceAgenticAI.Data;
using InvoiceAgenticAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceAgenticAI.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext _db;

        public ReviewController(AppDbContext db)
        {
            _db = db;
        }

        // LIST ONLY INVOICES THAT NEED HUMAN REVIEW
        public IActionResult Index()
        {
            var data = _db.InvoiceDocuments
                          .Where(x => x.ReviewStatus == "PendingHumanReview")
                          .OrderByDescending(x => x.InvoiceNumber)
                          .ToList();

            return View(data);
        }

        // GET EDIT
        public IActionResult Edit(int id)
        {
            var doc = _db.InvoiceDocuments.FirstOrDefault(x => x.Id == id);
            if (doc == null) return NotFound();

            return View(doc);
        }

        // POST EDIT
        [HttpPost]
        public IActionResult Edit(int id, string invoiceJson)
        {
            var doc = _db.InvoiceDocuments.FirstOrDefault(x => x.Id == id);
            if (doc == null) return NotFound();

            doc.InvoiceJson = invoiceJson;
            doc.ReviewStatus = "HumanApproved";
            doc.ConfidenceScore = 100;

            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }

}
